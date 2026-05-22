using System;
using Unity.GraphToolkit.Editor;
using UnityEditor.AssetImporters;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace EvieEngineNEXT.Einferia
{
    [ScriptedImporter(1, Einferia.AssetExtension)]
    public class DialogueGraphImporter : ScriptedImporter
    {
        public override void OnImportAsset(AssetImportContext ctx)
        {
            Einferia editorGraph = GraphDatabase.LoadGraphForImporter<Einferia>(ctx.assetPath);
            RuntimeDialogueGraph runtimeGraph = ScriptableObject.CreateInstance<RuntimeDialogueGraph>();
            var nodeIDMap = new Dictionary<INode, string>();

            foreach (var node in editorGraph.GetNodes())
            {
                nodeIDMap[node] = Guid.NewGuid().ToString();
            }

            var startNode = editorGraph.GetNodes().OfType<StartNode>().FirstOrDefault();

            if (startNode != null)
            {
                var entryPort = startNode.GetOutputPorts().FirstOrDefault()?.FirstConnectedPort;

                if (entryPort != null)
                {
                    runtimeGraph.EntryNodeID = nodeIDMap[entryPort.GetNode()];
                }
            }

            foreach (var iNode in editorGraph.GetNodes())
            {
                if (iNode is StartNode || iNode is EndNode)
                    continue;

                var runtimeNode = new RuntimeDialogueNode()
                {
                    NodeID = nodeIDMap[iNode]
                };

                switch (iNode)
                {
                    case DialogueNode dialogueNode:
                        ProcessDialogueNode(dialogueNode, runtimeNode, nodeIDMap);
                        break;
                    case AnswerNode answerNode:
                        ProcessChoiceNode(answerNode, runtimeNode, nodeIDMap);
                        break;
                    case ExternalFunctionNode externalFunction:
                        ProcessExternalFunctionNode(externalFunction, runtimeNode, nodeIDMap);
                        break;
                    case ConditionNode conditionNode:
                        ProcessConditionNode(conditionNode, runtimeNode, nodeIDMap);
                        break;
                }

                runtimeGraph.AllNodes.Add(runtimeNode);
            }

            ctx.AddObjectToAsset("RuntimeData", runtimeGraph);
            ctx.SetMainObject(runtimeGraph);
        }

        private void ProcessDialogueNode(
            DialogueNode node,
            RuntimeDialogueNode runtimeNode,
            Dictionary<INode, string> nodeIDMap)
        {
            runtimeNode.SpeakerName =
                GetPortValue<string>(node.GetInputPortByName("Name"));

            runtimeNode.DialogueText =
                GetPortValue<string>(node.GetInputPortByName("Dialogue"));

            runtimeNode.Avatar =
                GetPortValue<Sprite>(node.GetInputPortByName("Avatar"));

            var nextNodePort =
                node.GetOutputPortByName("out")?.FirstConnectedPort;

            if (nextNodePort != null)
            {
                runtimeNode.NextNodeID =
                    nodeIDMap[nextNodePort.GetNode()];
            }
        }

        private void ProcessChoiceNode(
            AnswerNode node,
            RuntimeDialogueNode runtimeNode,
            Dictionary<INode, string> nodeIDMap)
        {
            runtimeNode.SpeakerName =
                GetPortValue<string>(node.GetInputPortByName("Speaker"));

            runtimeNode.DialogueText =
                GetPortValue<string>(node.GetInputPortByName("Dialogue"));

            runtimeNode.Avatar =
                GetPortValue<Sprite>(node.GetInputPortByName("Avatar"));

            var choiceOutputPorts = node
                .GetOutputPorts()
                .Where(p => p.Name.StartsWith("Choice "));

            foreach (var outputPort in choiceOutputPorts)
            {
                var index = outputPort.Name.Substring("Choice ".Length);

                var textPort =
                    node.GetInputPortByName($"Choice Text {index}");

                var choiceData = new AnswerData()
                {
                    AnswerText = GetPortValue<string>(textPort),

                    DestinationNodeID =
                        outputPort.FirstConnectedPort != null
                            ? nodeIDMap[
                                outputPort.FirstConnectedPort.GetNode()]
                            : null
                };

                runtimeNode.Answers.Add(choiceData);
            }
        }
        
        private void ProcessExternalFunctionNode(
            ExternalFunctionNode node,
            RuntimeDialogueNode runtimeNode,
            Dictionary<INode, string> nodeIDMap)
        {
            runtimeNode.ExternalFunction =
                GetPortValue<string>(node.GetInputPortByName("Function Name"));

            var nextNodePort =
                node.GetOutputPortByName("out")?.FirstConnectedPort;

            if (nextNodePort != null)
            {
                runtimeNode.NextNodeID =
                    nodeIDMap[nextNodePort.GetNode()];
            }
        }
        
        private void ProcessConditionNode(
            ConditionNode node,
            RuntimeDialogueNode runtimeNode,
            Dictionary<INode, string> nodeIDMap)
        {
            runtimeNode.ConditionFunction =
                GetPortValue<string>(node.GetInputPortByName("Function Name"));

            runtimeNode.ConditionDefault =
                GetPortValue<bool>(node.GetInputPortByName("Default Value"));

            var truePort = node.GetOutputPortByName("True")?.FirstConnectedPort;
            var falsePort = node.GetOutputPortByName("False")?.FirstConnectedPort;

            if (truePort != null)
                runtimeNode.TrueNodeID = nodeIDMap[truePort.GetNode()];

            if (falsePort != null)
                runtimeNode.FalseNodeID = nodeIDMap[falsePort.GetNode()];
        }

        private T GetPortValue<T>(IPort port)
        {
            if (port == null)
                return default;

            if (port.IsConnected)
            {
                if (port.FirstConnectedPort.GetNode() is IVariableNode variableNode)
                {
                    variableNode.Variable.TryGetDefaultValue(out T value);
                    return value;
                }
            }

            port.TryGetValue(out T fallbackValue);
            return fallbackValue;
        }
    }
}