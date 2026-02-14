using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using XPlan.Observe;

namespace Granden.ElderCareAI
{
    public class ModelRepository : IModelRepository
    {
        private List<ChatModelObject> modelList;

        public ModelRepository(ChatModelList models)
        {
            this.modelList = models.modelList;
        }

        public Sprite GetSpriteById(string modelId)
        {
            if(modelList == null)
            {
                return null;
            }

            ChatModelObject obj = modelList.FirstOrDefault(e04 => e04.modelId == modelId);

            if (obj == null)
            {
                return null;
            }

            return obj.icon;
        }

        public GameObject GetModelById(string modelId)
        {
            if (modelList == null)
            {
                return null;
            }

            ChatModelObject obj = modelList.FirstOrDefault(e04 => e04.modelId == modelId);

            if (obj == null)
            {
                return null;
            }

            return obj.modelPrefab;
        }
    }
}
