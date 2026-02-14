using UnityEngine;

using XPlan;

namespace Granden.ElderCareAI
{
    public class ChatRoleItemViewModel : ItemViewModelBase
    {
        private ObservableProperty<Sprite> icon = new ObservableProperty<Sprite>();
        private ObservableProperty<string> name = new("");
        private ObservableProperty<string> desc = new("");
        private ObservableProperty<string> sex  = new("");

        public string RoleId { get; set; }

        public ChatRoleItemViewModel(RoleInfo info)
        {
            IModelRepository modelRepo  = GetService<IModelRepository>();
            RoleId                      = info.id;
            icon.Value                  = modelRepo.GetSpriteById(info.modelId);
            name.Value                  = info.name;
            desc.Value                  = info.description;
            sex.Value                   = GetStr(info.bIsMale ? "Key_Male":"Key_Female");
        }
    }
}
