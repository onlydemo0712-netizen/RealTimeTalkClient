using XPlan;
using XPlan.OpenAI;

namespace Granden.ElderCareAI
{
    public class ConversationPlayerUseCase : LogicComponent
    {
        private RealTimeAudioPlayer audioPlayer;

        public ConversationPlayerUseCase(RealTimeAudioPlayer audioPlayer)
        {
            this.audioPlayer = audioPlayer;
        }

        protected override void OnDispose(bool bAppQuit)
        {

        }

        /***********************
         * Notify 觸發
         * ********************/
        [NotifyHandler]
        public void PlayAISpeech(PlayAISpeechMsg msg)
        {
            if(audioPlayer == null)
            {
                return;
            }

            audioPlayer.StartPlay(() => 
            {
                msg.finishAction?.Invoke();
            });
        }

        [NotifyHandler]
        public void StopAISpeech(StopAISpeechMsg msg)
        {
            if (audioPlayer == null)
            {
                return;
            }

            audioPlayer.StopAndClear();
        }


        /*****************
         * 其他
         * ***************/

    }
}