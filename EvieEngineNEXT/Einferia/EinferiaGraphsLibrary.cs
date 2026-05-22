using System;
using System.Collections.Generic;
using UnityEngine;

namespace EvieEngineNEXT.Einferia
{
    [Serializable]
    public class EinferiaGraphItemLib
    {
        public RuntimeDialogueGraph RuntimeGraph;
        public string RuntimeGraphName;
    }
    
    [CreateAssetMenu(
        fileName = "New Einferia Graph Library",
        menuName = "Evie Engine NEXT/Einferia/Создать библиотеку диалоговых графов"
    )]
    public class EinferiaGraphsLibrary : ScriptableObject
    {
        public List<EinferiaGraphItemLib> Graphs = new();
    }
}