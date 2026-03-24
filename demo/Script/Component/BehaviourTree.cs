
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace BehaviourTree {

    
    public class BehaviourFunc {
        public string funcName;
        public System.Object[] param;

        public BehaviourFunc(KeyValuePair<string,JToken> item) {
            funcName = item.Key;
            param = item.Value.ToObject<System.Object[]>();
        }
        public BehaviourFunc() { }

        public bool CallFunc(System.Object target) {

            bool isOk =  (bool)Until.Apply(target, funcName, param);
            return isOk;
        }

        public void CallVoidFunc(System.Object target)
        {
           Until.Apply(target, funcName, param);
        }
    }
    public class BehaviourNode
    {
        public static string sequence = "sequence";
        public static string select = "select";
        public string type = "";
        public System.Object context = null;
        public List<BehaviourFunc> action = new List<BehaviourFunc>();
        public List<BehaviourNode> sub = new List<BehaviourNode>();
        private JObject config;

        public BehaviourNode(JObject config, System.Object context) {
            this.config = config;
            type = (string)config["type"];
            this.context = context;
            // JObject sub = config.sub ? config.sub : [];
            if (config["sub"] != null)
            {
                foreach (JObject item in config["sub"])
                {
                    sub.Add(new BehaviourNode(item,context));
                }
            }
            if (config["action"] != null) { 
                foreach (JObject aItem in config["action"]) {
                    foreach (var value in aItem)
                    {
                        action.Add(new BehaviourFunc(value));
                    }
                }
             }
        }

       public bool CallAction() {
            bool result = true;
            if (type == BehaviourNode.sequence)
            {

                //全部满足才满足
                result = true;
                foreach (BehaviourFunc func in action)
                {
                    //Debug.Log("func.funcName"+func.funcName+":"+ func.CallFunc(context));
                    if (!func.CallFunc(context)) {
                        Debug.Log("........");
                        return false;
                    }
                }
            }
            else 
            {
                result = false;
                //一个满足就满足
                foreach (BehaviourFunc func in action)
                {
                    if (func.CallFunc(context))
                    {

                        return true;
                    }
                }
            }

               return result;
        }

        bool CallSub()
        {
            bool result = true;
            if (type == BehaviourNode.sequence)
            {

                //全部满足才满足
                result = true;
                foreach (BehaviourNode node in sub)
                {
                    if (!node.CheckResult())
                    {

                        return false;
                    }
                }
            }
            else
            {
                result = false;
                //一个满足就满足
                foreach (BehaviourNode node in sub)
                {
                    if (node.CheckResult())
                    {

                        return true;
                    }
                }
            }

            return result;
        }


        public bool CheckResult(){
            if (sub.Count == 0)
            {
                //todo 叶节点
                return CallAction();

            }
            else if (action.Count == 0)
            {
                //todo 子节点
                return CallSub(); 
            }
            else {
                Debug.Log("配置错误"+ config);
                return true;
            }   
        }
    }
}



