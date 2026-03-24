using Newtonsoft.Json.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class JArrayAddRangeExample : MonoBehaviour
{
    void Start()
    {
        JArray array1 = JArray.Parse(@"
        [
            {
                ""id"": 70001,
                ""name"": ""善良"",
                ""message"": ""善良的人，通常不会行恶事"",
                ""isBuff"": false,
                ""buffBehavior"": null,
                ""curePrice"": 0
            }
        ]");

        JArray array2 = JArray.Parse(@"
        [
            {
                ""id"": 70002,
                ""name"": ""鬼魂的诅咒"",
                ""message"": ""遭受诅咒，放任不管的话难免会出些坏事"",
                ""isBuff"": true,
                ""buffBehavior"": ""ReduceAttrByHalf"",
                ""curePrice"": 10
            }
        ]");

        // 方法2: 使用AddRange（最简洁）
        JArray resultArray = new JArray();
        resultArray.AddRange(array1);
        resultArray.AddRange(array2);

        Debug.Log("合并结果（方法2）:");
        Debug.Log(resultArray.ToString(Newtonsoft.Json.Formatting.Indented));
    }
}