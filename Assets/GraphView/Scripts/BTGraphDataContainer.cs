using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BT
{
    /// <summary>
    /// Node‚ÆEdge‚Ìî•ñ‚ğ•Û‘¶‚µ‚Ä‚¨‚­ScriptableObject
    /// </summary>
    public class BTGraphDataContainer : ScriptableObject
    {
        public List<BTNodeData> Nodes = new List<BTNodeData>();
        public List<BTEdgeData> Edges = new List<BTEdgeData>();
    }
}
