using UnityEngine;
using Unity.GraphToolkit.Editor;
using System;
using UnityEngine.Events;

namespace EvieEngineNEXT.Einferia
{
    [Serializable]
    public class StartNode : Node
    {
        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            context.AddOutputPort("out").Build();
        }
    }

    [Serializable]
    public class EndNode : Node
    {
        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            context.AddInputPort("in").Build();
        }
    }
    
    [Serializable]
    public class DialogueNode : Node
    {
        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            context.AddInputPort("in").Build();
            context.AddOutputPort("out").Build();

            context.AddInputPort<string>("Name").Build();
            context.AddInputPort<string>("Dialogue").Build();
            context.AddInputPort<Sprite>("Avatar").Build();
        }
    }
    
    [Serializable]
    public class AnswerNode : Node
    {
        const string optionID = "portCount";

        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            context.AddInputPort("in").Build();

            context.AddInputPort<string>("Speaker").Build();
            context.AddInputPort<string>("Dialogue").Build();
            context.AddInputPort<Sprite>("Avatar").Build();

            var option = GetNodeOptionByName(optionID);
            option.TryGetValue(out int portCount);

            for (int i = 0; i < portCount; i++)
            {
                context.AddInputPort<string>($"Choice Text {i}").Build();
                context.AddOutputPort($"Choice {i}").Build();
            }
        }

        protected override void OnDefineOptions(IOptionDefinitionContext context)
        {
            context.AddOption<int>(optionID);
        }
    }
    
    [Serializable]
    public class ExternalFunctionNode : Node
    {
        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            context.AddInputPort("in").Build();
            context.AddOutputPort("out").Build();
            
            context.AddInputPort<string>("Function Name").Build();
        }
    }
    
    [Serializable]
    public class ConditionNode : Node
    {
        protected override void OnDefinePorts(IPortDefinitionContext context)
        {
            context.AddInputPort("in").Build();
            context.AddInputPort<string>("Function Name").Build();
            context.AddInputPort<bool>("Default Value").Build();

            context.AddOutputPort("True").Build();
            context.AddOutputPort("False").Build();
        }
    }
}