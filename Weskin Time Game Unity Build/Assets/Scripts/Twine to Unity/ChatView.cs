using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SimpleTwineDialogue
{
    /// <summary>
    /// Plays one Wesker chat per day.
    ///
    /// - Each day's chat starts at the passage tagged "day1", "day2", ... in Twine.
    /// - Optional requirement tags: any name + number, e.g. "trust3" ($trust >= 3) or "pet1" ($pet >= 1).
    ///   Several can be combined ("trust3 pet1" = both needed).
    ///   If several passages share a day tag, the most specific one whose requirements are met wins.
    /// - The chat starts the first time the player opens the Chatsim state that day.
    ///   Leaving Chatsim pauses it; coming back the same day resumes it.
    /// - When the day ends (bed or fainting), the chat is over: whatever was reached is final.
    /// - Every reply button costs Reply Energy Cost.
    /// - (set: $trust to it + 1) etc. changes numbers; (set: $gameState to "Ending_X") ends the game.
    ///
    /// IMPORTANT: put this on an object that is ALWAYS active (not on the chat canvas),
    /// otherwise turning the canvas off would kill the chat instead of pausing it.
    /// </summary>
    public class ChatView : MonoBehaviour
    {
        [Header("Story")]
        [Tooltip("Your exported Twee file, renamed to end in .txt so Unity imports it.")]
        public TextAsset tweeFile;

        [Tooltip("Day tags look like this plus the day number: day1, day2, ...")]
        public string dayTagPrefix = "day";

        [Tooltip("Passages with this Twine tag show Unity's name screen instead of their contents.")]
        public string nameInputTag = "nameinput";

        [Tooltip("Played after the name is confirmed, ONLY if the name passage has no link of its own.")]
        public string afterNamePassage = "";

        [Tooltip("Used until the player types their name.")]
        public string playerName = "You";

        [Header("Name screen")]
        [Tooltip("The TMP Input Field where the player types their name.")]
        public TMP_InputField nameInput;

        [Tooltip("The panel holding the name screen.")]
        public GameObject nameScreen;

        [Header("Chat area")]
        public ScrollRect scrollRect;
        public Transform messageContainer;
        public ChatMessageView leftMessagePrefab;
        public ChatMessageView rightMessagePrefab;
        public ChatMessageView systemNoticePrefab;

        [Header("Reply buttons")]
        public Transform choiceContainer;
        public Button choiceButtonPrefab;

        [Header("Energy")]
        [Tooltip("Energy spent every time the player clicks a reply.")]
        public float replyEnergyCost = 10f;

        [Header("Game state")]
        [Tooltip("Seconds to wait after a passage's last message before an ending starts.")]
        public float stateDelay = 2f;

        Dictionary<string, TweeParser.Passage> passages;
        Dictionary<string, ChatCharacter> characters;
        readonly Dictionary<string, int> numbers = new Dictionary<string, int>();

        int pickedDay = -1;            // which day todaysPassage belongs to
        string todaysPassage;          // null = no chat for today
        bool todaysChatStarted;
        bool todaysChatOver;
        TweeParser.Passage currentPassage;
        bool paused = true;

        public Dictionary<string, TweeParser.Passage> Passages => passages;
        public Dictionary<string, ChatCharacter> Characters => characters;

        /// <summary>True once today's chat has finished, been cut off, or there is none.</summary>
        public bool IsTodaysChatOver => todaysChatOver;

        /// <summary>True if the player opened today's chat at least once.</summary>
        public bool TodaysChatStarted => todaysChatStarted;

        // ───────────────────────── setup ─────────────────────────

        void Awake()
        {
            // Read the whole story once, and the characters from the "startup" passage.
            passages = new TweeParser().ParseTweeFileFromText(tweeFile.text);
            characters = ChatScriptReader.LoadCharacters(passages);

            if (nameScreen != null)
                nameScreen.SetActive(false);
        }

        void OnEnable()
        {
            GameStateManager.OnGameStateChanged += HandleState;
            DayManager.OnDayStarted += HandleDayStarted;
            DayManager.OnDayEnded += HandleDayEnded;
        }

        void OnDisable()
        {
            GameStateManager.OnGameStateChanged -= HandleState;
            DayManager.OnDayStarted -= HandleDayStarted;
            DayManager.OnDayEnded -= HandleDayEnded;
        }

        // ───────────────────────── numbers ($trust etc.) ─────────────────────────

        /// <summary>Reads a Twine number such as $trust (0 if never set).</summary>
        public int GetNumber(string variable)
        {
            return numbers.TryGetValue(variable, out var value) ? value : 0;
        }

        /// <summary>Sets a Twine number from Unity code.</summary>
        public void SetNumber(string variable, int value)
        {
            numbers[variable] = value;
        }

        /// <summary>A copy of every Twine number ($trust, $pet...). Used by CheckpointManager.</summary>
        public Dictionary<string, int> GetAllNumbers()
        {
            return new Dictionary<string, int>(numbers);
        }

        /// <summary>Replaces every Twine number with saved values. Used by CheckpointManager.</summary>
        public void SetAllNumbers(Dictionary<string, int> values)
        {
            numbers.Clear();
            foreach (var pair in values)
                numbers[pair.Key] = pair.Value;
        }

        void ApplyNumberChanges(TweeParser.Passage passage)
        {
            foreach (var change in ChatScriptReader.GetNumberChanges(passage))
            {
                int newValue = change.Relative ? GetNumber(change.Variable) + change.Amount : change.Amount;
                numbers[change.Variable] = newValue;
                Debug.Log($"ChatView: ${change.Variable} is now {newValue}");
            }
        }

        // ───────────────────────── days and states ─────────────────────────

        void HandleDayStarted(int day)
        {
            StopChat();
            ClearWindow();

            pickedDay = day;
            todaysPassage = PickPassageForDay(day);
            todaysChatStarted = false;
            todaysChatOver = todaysPassage == null;

            if (todaysPassage == null)
                Debug.Log($"ChatView: no chat for day {day}.");
        }

        void HandleDayEnded(int day)
        {
            // The day is over: whatever progress was made in today's chat is final.
            StopChat();
            todaysChatOver = true;
        }

        void HandleState(GameState state)
        {
            // Safety net in case the day started before this object was listening.
            if (DayManager.Instance != null && pickedDay != DayManager.Instance.CurrentDay)
                HandleDayStarted(DayManager.Instance.CurrentDay);

            paused = state != GameState.Chatsim;

            // First time opening the chat today: start it.
            if (!paused && !todaysChatStarted && !todaysChatOver)
            {
                todaysChatStarted = true;
                Play(todaysPassage);
            }
        }

        // A requirement tag: letters then a number, e.g. "trust3", "pet1", "trust-2"
        static readonly Regex RequirementTagRegex = new Regex(@"^(?<var>[a-z_]+)(?<n>-?\d+)$");

        /// <summary>
        /// Finds the passage tagged day{N}. Any other tag like "trust3" or "pet1" is a requirement
        /// ($trust >= 3, $pet >= 1). Among the passages whose requirements are all met, the most
        /// specific wins: more requirement tags first, then higher numbers. A passage with no
        /// requirement tags is the fallback.
        /// </summary>
        string PickPassageForDay(int day)
        {
            string dayTag = (dayTagPrefix + day).ToLowerInvariant();
            string dayPrefix = dayTagPrefix.ToLowerInvariant();

            string best = null;
            int bestCount = -1;
            int bestTotal = int.MinValue;

            foreach (var passage in passages.Values)
            {
                var tags = passage.Tags.Select(t => t.ToLowerInvariant()).ToArray();
                if (!tags.Contains(dayTag))
                    continue;

                bool allMet = true;
                int count = 0;
                int total = 0;

                foreach (var tag in tags)
                {
                    if (tag.StartsWith(dayPrefix))
                        continue; // day tags (day4, Day6) are not requirements

                    var m = RequirementTagRegex.Match(tag);
                    if (!m.Success)
                        continue; // ordinary tag, e.g. "startup"

                    int needed = int.Parse(m.Groups["n"].Value);
                    count++;
                    total += needed;

                    if (GetNumber(m.Groups["var"].Value) < needed)
                    {
                        allMet = false;
                        break;
                    }
                }

                if (!allMet)
                    continue; // player doesn't qualify for this version

                if (best == null || count > bestCount || (count == bestCount && total > bestTotal))
                {
                    best = passage.Title;
                    bestCount = count;
                    bestTotal = total;
                }
            }

            return best;
        }

        // ───────────────────────── playing ─────────────────────────

        void Play(string title)
        {
            StopChat();
            StartCoroutine(RunFrom(title));
        }

        void StopChat()
        {
            StopAllCoroutines();
            ClearChoices();
        }

        /// <summary>Waits the given seconds, but the clock stops while the chat is paused.</summary>
        IEnumerator Wait(float seconds)
        {
            while (seconds > 0f)
            {
                if (!paused)
                    seconds -= Time.deltaTime;
                yield return null;
            }
        }

        IEnumerator RunFrom(string title)
        {
            string next = title;

            while (next != null)
            {
                string passageTitle = next.Trim();
                next = null;

                if (!passages.TryGetValue(passageTitle, out var passage))
                {
                    Debug.LogError(
                        $"ChatView: no passage named '{passageTitle}' in '{tweeFile.name}'. " +
                        $"Check spelling, spaces and '...' vs '…'.\n" +
                        $"Passages found ({passages.Count}): " + string.Join(" | ", passages.Keys));
                    todaysChatOver = true;
                    yield break;
                }

                currentPassage = passage;
                ClearChoices();
                ApplyNumberChanges(passage);

                // Twine's name-entry passage: Unity uses its own name screen instead.
                if (passage.Tags.Contains(nameInputTag))
                {
                    ShowNameScreen();
                    yield break;
                }

                // Delays count from the start of the passage, like Harlowe's (after:).
                var events = ChatScriptReader.GetEvents(passage, characters, playerName);
                float elapsed = 0f;
                foreach (var e in events)
                {
                    if (e.Delay > elapsed)
                    {
                        yield return Wait(e.Delay - elapsed);
                        elapsed = e.Delay;
                    }
                    ShowEvent(e);
                }

                // (set: $gameState to "Ending_StopWesker") ends the game right here.
                var newState = ChatScriptReader.GetStateChange(passage);
                if (newState != null)
                {
                    yield return Wait(stateDelay); // let the last message be read
                    todaysChatOver = true;
                    if (GameStateManager.Instance != null)
                        GameStateManager.Instance.SetStateFromTwine(newState);
                    yield break;
                }

                // (live: 5s)[(goto: "Next")] moves on by itself, like in Twine.
                var autoGoto = ChatScriptReader.GetAutoGoto(passage);
                if (autoGoto != null)
                {
                    if (autoGoto.Delay > elapsed)
                        yield return Wait(autoGoto.Delay - elapsed);
                    next = autoGoto.Target;
                    continue;
                }

                // No links left = the conversation is finished for today.
                if (passage.ParsedChoices.Count == 0)
                {
                    todaysChatOver = true;
                    yield break;
                }

                ShowChoices(passage);
            }
        }

        // ───────────────────────── replies ─────────────────────────

        void ShowChoices(TweeParser.Passage passage)
        {
            foreach (var choice in passage.ParsedChoices)
            {
                var button = Instantiate(choiceButtonPrefab, choiceContainer);
                button.GetComponentInChildren<TMP_Text>().text =
                    ChatScriptReader.ResolveText(choice.Text, characters, playerName);

                string target = choice.Target; // copy for the click handler
                button.onClick.AddListener(() => ChooseReply(target));
            }
        }

        void ChooseReply(string target)
        {
            var energy = EnergyManager.Instance;
            if (energy != null)
            {
                if (energy.IsFainting)
                    return;                       // too late, the day is ending
                energy.Spend(replyEnergyCost);    // may start the faint; Wesker's answer still plays
            }

            Play(target);
        }

        void ClearChoices()
        {
            if (choiceContainer == null) return;
            foreach (Transform child in choiceContainer)
                Destroy(child.gameObject);
        }

        void ClearWindow()
        {
            if (messageContainer != null)
            {
                foreach (Transform child in messageContainer)
                    Destroy(child.gameObject);
            }
            ClearChoices();
            if (nameScreen != null)
                nameScreen.SetActive(false);
        }

        // ───────────────────────── name screen ─────────────────────────

        /// <summary>Sets the player's name. Same job as (set: $player's name to $name) in Twine.</summary>
        public void SetPlayerName(string name)
        {
            if (!string.IsNullOrWhiteSpace(name))
                playerName = name.Trim();

            if (characters.TryGetValue("player", out var player))
                player.Name = playerName;
        }

        void ShowNameScreen()
        {
            if (nameScreen == null)
            {
                Debug.LogError("ChatView: reached a name passage, but the Name Screen slot is empty.");
                return;
            }

            nameScreen.SetActive(true);
            if (nameInput != null)
            {
                nameInput.text = "";
                nameInput.ActivateInputField(); // put the cursor in the box
            }
        }

        /// <summary>
        /// Hook this to the name screen's Confirm button (On Click).
        /// Continues to the name passage's own link, or After Name Passage if it has none.
        /// </summary>
        public void StartChatFromInput()
        {
            if (nameInput != null && string.IsNullOrWhiteSpace(nameInput.text))
                return; // nothing typed yet; stay on the name screen

            if (nameScreen != null)
                nameScreen.SetActive(false);

            SetPlayerName(nameInput != null ? nameInput.text : playerName);

            string next = null;
            if (currentPassage != null && currentPassage.ParsedChoices.Count > 0)
                next = currentPassage.ParsedChoices[0].Target;
            else if (!string.IsNullOrWhiteSpace(afterNamePassage))
                next = afterNamePassage;

            if (next != null)
                Play(next);
            else
                todaysChatOver = true;
        }

        // ───────────────────────── showing messages ─────────────────────────

        void ShowEvent(ChatEvent e)
        {
            if (e.Type == ChatEventType.SystemNotice)
            {
                Instantiate(systemNoticePrefab, messageContainer).ShowNotice(e.Text);
            }
            else
            {
                if (!characters.TryGetValue(e.SpeakerKey, out var speaker))
                    return; // ChatScriptReader already logged a warning for unknown speakers.

                var prefab = speaker.IsRight ? rightMessagePrefab : leftMessagePrefab;
                Instantiate(prefab, messageContainer).ShowMessage(speaker, e.Text);
            }

            StartCoroutine(ScrollToBottom());
        }

        IEnumerator ScrollToBottom()
        {
            yield return null; // wait a frame so the layout includes the new message
            Canvas.ForceUpdateCanvases();
            if (scrollRect != null)
                scrollRect.verticalNormalizedPosition = 0f; // 0 = bottom
        }
    }
}