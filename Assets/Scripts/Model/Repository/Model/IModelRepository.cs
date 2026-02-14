using System;
using UnityEngine;

namespace Granden.ElderCareAI
{   
    public interface IModelRepository
    {
        Sprite GetSpriteById(string modelId);
        GameObject GetModelById(string modelId);
    }
}
