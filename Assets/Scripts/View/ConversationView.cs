using UnityEngine;
using UnityEngine.UI;
using XPlan;
using XPlan.UI;

namespace Granden.ElderCareAI
{
    public class ConversationView : ViewBase<ConversationViewModel>
    {
        [SerializeField] private Image speakCDImg;
        [SerializeField] private Toggle speakTgl;
        [SerializeField] private GameObject aiSpeechBubble;
        [SerializeField] private GameObject userSpeechBubble;
        [SerializeField] private Text aiSpeechTxt;
        [SerializeField] private Text userSpeechTxt;

        [SerializeField] private Image tensDigitImg;
        [SerializeField] private Image unitsDigitImg;

        [SerializeField] private Sprite[] numberSprites;

        /******************************
         * OB Binding
         * ***************************/
        [ObBinding]
        public void OnNumOfSentencesChange(int conversationNum)
        {
            ChangeNumOfConversation(conversationNum);
        }

        [ObBinding]
        public void OnAiSpeechChange(string speechStr)
        {
            SpeechState speechState = string.IsNullOrEmpty(speechStr)? SpeechState.None: SpeechState.AI;

            RefreshView(speechState);
        }

        [ObBinding]
        public void OnUserSpeechChange(string speechStr)
        {
            SpeechState speechState = string.IsNullOrEmpty(speechStr) ? SpeechState.None : SpeechState.User;

            RefreshView(speechState);
        }

        [ObBinding]
        public void OnCanRecordChange(bool b)
        {
            if(b)
            {
                RefreshView(SpeechState.None);
            }
            else
            {
                RefreshView(SpeechState.CantTalk);
            }
        }

        [ObBinding]
        public void OnCurrSpeakTimeRatioChange(float ratio)
        {
            speakCDImg.gameObject.SetActive(ratio < 1f );
            speakCDImg.fillAmount = 1 - ratio;
        }

        /******************************
         * 其他
         * ***************************/
        private void ChangeNumOfConversation(int num)
        {
            num                     = Mathf.Clamp(num, 0, 99);

            tensDigitImg.enabled    = true;
            unitsDigitImg.enabled   = true;

            tensDigitImg.sprite     = numberSprites[num / 10];
            unitsDigitImg.sprite    = numberSprites[num % 10];
        }

        private void RefreshView(SpeechState speechState)
        {
            speakTgl.gameObject.SetActive(false);
            aiSpeechBubble.SetActive(false);
            userSpeechBubble.SetActive(false);

            switch (speechState)
            {
                case SpeechState.None:
                    speakTgl.SetIsOnWithoutNotify(false);
                    speakTgl.gameObject.SetActive(true);
                    break;
                case SpeechState.AI:
                    aiSpeechBubble.SetActive(true);
                    break;
                case SpeechState.User:
                    userSpeechBubble.SetActive(true);
                    break;
                case SpeechState.CantTalk:
                    // Do nothing 等AI回覆
                    break;
            }
        }
    }
}
