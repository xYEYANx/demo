using BehaviourTree;
using Newtonsoft.Json.Linq;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using Unity.VisualScripting.FullSerializer;
using UnityEngine;

public class Until
{
    public static void DealBehaviourList(JArray behavirourList,object context)
    {
        for (int i = 0; i < behavirourList.Count; i++)
        {
            var behaviourItem = behavirourList[i];
            BehaviourNode node = new BehaviourNode((JObject)behaviourItem["condition"], context);
            //Debug.Log("sideEvent node.CallAction()" + node.CheckResult());
            if (node.CheckResult())
            {
                Until.DealResultActionHandle((JArray)behaviourItem["result"], context);
            }
        }
    }

    public static void DealResultActionHandle(JArray action,object context) {
        List<BehaviourFunc> funcList = ConfigManager.Instance.DealResultActionHandle(action);
        foreach (BehaviourFunc func in funcList)
        {
            func.CallVoidFunc(context);
        }
    }
    public static object Apply( object target, string methodName, params object[] args)
    {
        //UnityEngine.Debug.Log(methodName + " " + args.Length);  
        var method = target.GetType().GetMethod(methodName);
        return method.Invoke(target, args);
    }

    public static object GetPropertyValue(object obj, string propertyName)
    {
        if (obj == null || string.IsNullOrEmpty(propertyName))
            return null;

        var property = obj.GetType().GetProperty(propertyName);
        return property?.GetValue(obj);
    }

    // 泛型版本，直接返回指定类型
    public static T GetPropertyValue<T>(object obj, string propertyName)
    {
        var value = Until.GetPropertyValue(obj,propertyName);
        return value == null ? default(T) : (T)value;
    }
    public static T GetDynamicValue<T>(dynamic obj, string memberName)
    {
        if (obj == null) return default(T);

        // 获取对象的实际类型
        Type type = obj.GetType();
        UnityEngine.Debug.LogWarning("当前反射种类为：" + type);
        // 查找字段
        FieldInfo field = type.GetField(memberName,
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

        if (field != null)
        {
            return (T)field.GetValue(obj);
        }

        // 查找属性
        PropertyInfo property = type.GetProperty(memberName,
            BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);

        if (property != null)
        {
            return (T)property.GetValue(obj);
        }

        return default(T);
    }
    public static bool CheckAttr(object context,string attrName,string op, int value) {
        int attrValue = Until.GetPropertyValue<int>(context, attrName);
        return Until.ApplyOperator(op,attrValue,value);
    }

    public static bool ApplyOperator(string op, int a, int b)
    {
        return op switch
        {
            ">" => a > b,
            "<" => a < b,
            "==" => a == b,
            ">=" => a >= b,
            "<=" => a <= b,
            _ => throw  new ArgumentException($"不支持的操作符: {op}")
        };
    }

    public static bool ContainsSubset<T>(List<T> listA, List<T> listB)
    {
        // 创建HashSet优化查找效率
        HashSet<T> setA = new HashSet<T>(listA);
        return listB.All(item => setA.Contains(item));
    }

    /// <summary>
    /// 安全访问集合元素，超出范围时返回 null
    /// </summary>
    /// <typeparam name="T">集合元素类型（必须是引用类型，才能返回 null）</typeparam>
    /// <param name="collection">目标集合</param>
    /// <param name="index">访问索引</param>
    /// <returns>索引对应的元素，或 null（索引无效时）</returns>
    public static T GetValueOrNull<T>(IReadOnlyList<T> collection, int index) where T : class
    {
        // 检查集合是否为 null，或索引是否超出范围（负数或大于等于集合长度）
        if (collection == null || index < 0 || index >= collection.Count)
        {
            return null;
        }
        return collection[index];
    }
}
