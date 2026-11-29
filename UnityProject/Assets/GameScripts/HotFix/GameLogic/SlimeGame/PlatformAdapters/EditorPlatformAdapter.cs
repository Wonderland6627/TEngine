using Cysharp.Threading.Tasks;

namespace GameLogic.Network
{
    /// <summary>
    /// Editor平台适配器（测试模式）
    /// </summary>
    public class EditorPlatformAdapter : IPlatformAdapter
    {
        private const string PREF_KEY = "EditorIdentityKey";
        
        public string PlatformName => "Editor";
        
        public bool RequiresSDKInit => false;

        /// <summary>
        /// 获取编辑器工具栏中当前填写的身份 ID。
        /// </summary>
        public static string CurrentIdentityKey
        {
            get
            {
#if UNITY_EDITOR
                string identityKey = UnityEditor.EditorPrefs.GetString(PREF_KEY, "");
                identityKey = string.IsNullOrEmpty(identityKey) ? "" : identityKey.Trim();
                return string.IsNullOrEmpty(identityKey) ? "default" : identityKey;
#else
                return "default";
#endif
            }
        }
        
        public UniTask<bool> InitSDK()
        {
            return UniTask.FromResult(true);
        }
        
        public UniTask<string> GetLoginCode()
        {
            return UniTask.FromResult(CurrentIdentityKey);
        }
    }
}

