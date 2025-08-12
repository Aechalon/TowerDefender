public class BaseGold
{
#if UNITY_EDITOR
       public int Gold = 99999;
#elif UNITY_WEBGL && !UNITY_EDITOR
       public int Gold = 300;
#endif


    public void AddGold(int gold) => Gold += gold;
    public void ModifyGold(int gold) => Gold = gold;

}
