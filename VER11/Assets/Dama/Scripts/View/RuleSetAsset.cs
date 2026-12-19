using UnityEngine;

namespace Dama
{
    /// <summary>Regles editables dans l'Inspector (Create > Dama > Rule Set).</summary>
    [CreateAssetMenu(menuName = "Dama/Rule Set", fileName = "MoroccanRules")]
    public class RuleSetAsset : ScriptableObject
    {
        public RuleSet rules = new RuleSet();
    }
}
