using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;

namespace Runix.UI.CharacterBuild
{
    public abstract class SelectButtonBase<T> : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
        where T : ScriptableObject
    {
        [SerializeField] TMP_Text description, nameText;
        [FormerlySerializedAs("deckSO")]
        [FormerlySerializedAs("abilitySO")]
        [FormerlySerializedAs("DeskEnemies")]
        [SerializeField] protected T data;
        [SerializeField] string normaltext = "";

        protected abstract Sprite GetIcon(T data);
        protected abstract string GetDescription(T data);
        protected abstract string GetName(T data);

        void Start()
        {
            var icon = GetIcon(data);
            GetComponent<ImageHandler>().ChangeImage(icon);
            GetComponent<SelectImage>().Sprite = icon;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (description != null) description.text = GetDescription(data);
            if (nameText != null) nameText.text = GetName(data);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (description != null) description.text = normaltext;
            if (nameText != null) nameText.text = normaltext;
        }
    }
}