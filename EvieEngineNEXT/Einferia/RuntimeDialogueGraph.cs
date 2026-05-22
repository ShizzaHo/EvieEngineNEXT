using System;
using System.Collections.Generic;
using UnityEngine;

public class RuntimeDialogueGraph : ScriptableObject 
{
    public string EntryNodeID;
    public List<RuntimeDialogueNode> AllNodes = new List<RuntimeDialogueNode>();
}

[Serializable]
public class RuntimeDialogueNode
{
    public string NodeID;
    public string SpeakerName;
    public string DialogueText;
    public Sprite Avatar;
    
    public string ExternalFunction;
    
    public string ConditionFunction;
    public bool ConditionDefault;
    public string TrueNodeID;
    public string FalseNodeID;
    
    public List<AnswerData> Answers = new List<AnswerData>();
    
    public string NextNodeID;
}

[Serializable]
public class AnswerData
{
    public string AnswerText;
    public string DestinationNodeID;
}