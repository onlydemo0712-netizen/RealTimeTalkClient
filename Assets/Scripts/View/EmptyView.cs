using UnityEngine;
using XPlan.UI;

namespace Granden.ElderCareAI
{
    public class EmptyView : MonoBehaviour, IUIView
    {
        public int SortIdx { get; set; }

        public void RefreshLanguage(int currLang)
        {

        }

        public GameObject GetUIGameObject()
        {
            return gameObject;
        }

        public void SetVisibility(bool b)
        {
            gameObject.SetActive(b);
        }
    }
}