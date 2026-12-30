using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

namespace EvieEngineNEXT.Einferia
{
    public class EinferiaManager : MonoBehaviour
    {
        #region Singleton

        public static EinferiaManager Instance;

        #endregion
        #region Dialogue Graphs

        [Header("Dialogue Graphs")]
        public EinferiaGraphsLibrary[] DialogueGraphs;

        private RuntimeDialogueGraph _currentRuntimeGraph;

        private readonly Dictionary<string, RuntimeDialogueNode> _nodeLookup =
            new Dictionary<string, RuntimeDialogueNode>();

        private RuntimeDialogueNode _currentNode;

        #endregion
        #region UI Components

        [Header("UI Components")]
        public GameObject DialoguePanel;
        public TMP_Text SpeakerNameText;
        public TMP_Text DialogueText;
        public Image Avatar;

        [Header("Answer Button UI")]
        public GameObject AnswerPanel;
        public GameObject AnswerButtonPrefab;
        public Transform AnswerButtonContainer;

        [Header("Answer Displaying")]
        public bool showOnlyAnswersPanel = false;

        #endregion
        
        #region Private Variables
        
        private readonly Dictionary<string, Action> _externalFunctions = new Dictionary<string, Action>();
        
        private readonly Dictionary<string, Func<bool>> _conditionFunctions = new Dictionary<string, Func<bool>>();
        
        #endregion
        
        #region Localization Settings

        [Header("Use Localization")]
        public bool isNeedLocalized;
        public string namesTableName;
        public string dialogueTableName;

        #endregion
        #region TypeWriter Settings

        [Header("TypeWriter")]
        public bool useTypeWriter = true;

        [Range(0.001f, 0.2f)]
        public float typeSpeed = 0.03f;

        private Coroutine _typingCoroutine;
        private bool _isTyping;
        private string _fullDialogueText;

        #endregion
        
        #region Unity Methods

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                return;
            }

            Destroy(gameObject);
        }

        private void Update()
        {
            if (Mouse.current == null) return;
            if (!Mouse.current.leftButton.wasPressedThisFrame) return;
            if (_currentNode == null) return;

            if (_isTyping)
            {
                SkipTyping();
                return;
            }

            if (_currentNode.Answers.Count > 0) return;

            if (!string.IsNullOrEmpty(_currentNode.NextNodeID))
                ShowNode(_currentNode.NextNodeID);
            else
                EndDialogue();
        }

        #endregion

        #region Dialogue Logic

        public void StartDialog(string dialogueName)
        {
            _currentRuntimeGraph = null;

            foreach (var library in DialogueGraphs)
            {
                if (library == null)
                    continue;

                foreach (var graphItem in library.Graphs)
                {
                    if (graphItem.RuntimeGraphName != dialogueName)
                        continue;

                    _currentRuntimeGraph =
                        graphItem.RuntimeGraph;

                    break;
                }

                if (_currentRuntimeGraph != null)
                    break;
            }

            if (_currentRuntimeGraph == null)
            {
                Debug.LogError(
                    $"Диалоговый граф с именем '{dialogueName}' не найден."
                );

                return;
            }

            BuildNodeLookup();

            if (!string.IsNullOrEmpty(
                    _currentRuntimeGraph.EntryNodeID))
            {
                ShowNode(
                    _currentRuntimeGraph.EntryNodeID
                );
            }
            else
            {
                EndDialogue();
            }
        }

        private const int MaxAutomaticSteps = 256;
        private int navigationVersion;

        private void ShowNode(string nodeID)
        {
            int version = ++navigationVersion;
            StopTypingCoroutine();
            _isTyping = false;

            for (int step = 0; step <= MaxAutomaticSteps; step++)
            {
                if (string.IsNullOrEmpty(nodeID) || !_nodeLookup.TryGetValue(nodeID, out var node))
                {
                    EndDialogue();
                    return;
                }
                _currentNode = node;
                bool external = !string.IsNullOrEmpty(node.ExternalFunction);
                if (!external && string.IsNullOrEmpty(node.ConditionFunction))
                {
                    SetupDialogueUI();
                    SetupSpeakerName();
                    SetupDialogueText();
                    SetupAvatar();
                    return;
                }

                if (step == MaxAutomaticSteps) break;
                if (external)
                {
                    InvokeExternalFunction(node.ExternalFunction);
                    nodeID = node.NextNodeID;
                }
                else
                {
                    bool result = InvokeCondition(node.ConditionFunction, node.ConditionDefault);
                    nodeID = result ? node.TrueNodeID : node.FalseNodeID;
                }
                // A callback may have started a different dialogue.
                if (version != navigationVersion) return;
            }

            Debug.LogError($"Einferia: automatic transition limit reached at {nodeID}.");
            EndDialogue();
        }

        private void EndDialogue()
        {
            navigationVersion++;
            StopTypingCoroutine();
            _currentNode = null;
            _isTyping = false;
            if (AnswerPanel) AnswerPanel.SetActive(false);
            if (DialoguePanel) DialoguePanel.SetActive(false);
        }

        #endregion

        #region Dialogue Setup

        private void BuildNodeLookup()
        {
            _nodeLookup.Clear();

            foreach (var node in _currentRuntimeGraph.AllNodes)
            {
                _nodeLookup[node.NodeID] = node;
            }
        }

        private void SetupDialogueUI()
        {
            DialoguePanel.SetActive(true);
            AnswerPanel.SetActive(false);
        }

        private void SetupSpeakerName()
        {
            SetTextFormatted(
                SpeakerNameText,
                _currentNode.SpeakerName,
                namesTableName
            );
        }

        private void SetupDialogueText()
        {
            _fullDialogueText = GetLocalizedText(
                _currentNode.DialogueText,
                dialogueTableName
            );

            StopTypingCoroutine();

            if (useTypeWriter)
            {
                _typingCoroutine = StartCoroutine(
                    TypeWriter(_fullDialogueText, CreateAnswers) 
                );
            }
            else
            {
                DialogueText.text = _fullDialogueText;
                _isTyping = false;
                CreateAnswers(); 
            }
        }

        private void SetupAvatar()
        {
            Avatar.sprite =
                _currentNode.Avatar;
        }

        #endregion

        #region Answers

        private void CreateAnswers()
        {
            ClearAnswerButtons();

            if (_currentNode.Answers.Count <= 0)
                return;

            AnswerPanel.SetActive(true);

            if (showOnlyAnswersPanel)
            {
                DialoguePanel.SetActive(false);
            }

            foreach (var choice in _currentNode.Answers)
            {
                GameObject button =
                    Instantiate(
                        AnswerButtonPrefab,
                        AnswerButtonContainer
                    );

                TMP_Text buttonText =
                    button.GetComponentInChildren<TMP_Text>();

                if (buttonText != null)
                {
                    SetTextFormatted(
                        buttonText,
                        choice.AnswerText,
                        dialogueTableName
                    );
                }

                button
                    .GetComponent<Button>()
                    .onClick
                    .AddListener(() =>
                    {
                        if (!string.IsNullOrEmpty(
                                choice.DestinationNodeID))
                        {
                            ShowNode(
                                choice.DestinationNodeID
                            );
                        }
                        else
                        {
                            EndDialogue();
                        }
                    });
            }
        }

        private void ClearAnswerButtons()
        {
            foreach (Transform child
                     in AnswerButtonContainer)
            {
                Destroy(child.gameObject);
            }
        }

        #endregion
        
        #region External Functions

        public void ExternalFunctionSubscribe(string functionName, Action callback)
        {
            if (_externalFunctions.ContainsKey(functionName))
                _externalFunctions[functionName] += callback;
            else
                _externalFunctions[functionName] = callback;
        }

        public void ExternalFunctionUnsubscribe(string functionName, Action callback)
        {
            if (_externalFunctions.ContainsKey(functionName))
                _externalFunctions[functionName] -= callback;
        }

        private void InvokeExternalFunction(string functionName)
        {
            if (string.IsNullOrEmpty(functionName)) return;
    
            if (_externalFunctions.TryGetValue(functionName, out var callback))
                callback?.Invoke();
            else
                Debug.LogWarning($"Einferia: подписчик для '{functionName}' не найден.");
        }

        #endregion
        
        #region Conditions

        public void ConditionSubscribe(string functionName, Func<bool> callback)
        {
            _conditionFunctions[functionName] = callback;
        }

        public void ConditionUnsubscribe(string functionName)
        {
            _conditionFunctions.Remove(functionName);
        }

        private bool InvokeCondition(string functionName, bool defaultValue)
        {
            if (_conditionFunctions.TryGetValue(functionName, out var callback))
                return callback.Invoke();

            Debug.LogWarning($"Einferia: условие '{functionName}' не найдено, используется дефолт: {defaultValue}");
            return defaultValue;
        }
        
        #endregion
        
        #region TypeWriter

        private IEnumerator TypeWriter(string text, Action onComplete = null)
        {
            _isTyping = true;
            DialogueText.text = "";

            int i = 0;

            while (i < text.Length)
            {
                if (text[i] == '<')
                {
                    int closingIndex = text.IndexOf('>', i);

                    if (closingIndex != -1)
                    {
                        string tag = text.Substring(i, closingIndex - i + 1);
                        DialogueText.text += tag;
                        i = closingIndex + 1;
                        continue;
                    }
                }

                DialogueText.text += text[i];
                i++;

                yield return new WaitForSeconds(typeSpeed);
            }

            _isTyping = false;
            onComplete?.Invoke(); // ← кнопки появятся только после печати
        }

        private void SkipTyping()
        {
            StopTypingCoroutine();
            DialogueText.text = _fullDialogueText;
            _isTyping = false;
            CreateAnswers(); // ← показать кнопки при скипе
        }

        private void StopTypingCoroutine()
        {
            if (_typingCoroutine == null)
                return;

            StopCoroutine(_typingCoroutine);
            _typingCoroutine = null;
        }

        #endregion

        #region Localization

        public void SetTextFormatted(
            TMP_Text textElement,
            string text,
            string localizationGroupName)
        {
            textElement.text =
                GetLocalizedText(
                    text,
                    localizationGroupName
                );
        }

        private string GetLocalizedText(
            string text,
            string localizationGroupName)
        {
            string resultString = text;

            if (isNeedLocalized)
            {
                resultString =
                    LocalizationSettings
                        .StringDatabase
                        .GetLocalizedString(
                            localizationGroupName,
                            text
                        );
            }

            return resultString;
        }

        #endregion
    }
}