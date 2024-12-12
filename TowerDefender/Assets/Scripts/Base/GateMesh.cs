public static class GateMesh 
{
    public static readonly string LargeGateMeshPrefabPath = "LargeGateMesh/";
    public static readonly string SmallGateMeshPrefabPath = "SmallGateMesh/";

    public static readonly string[] SmallGatePart = new string[4]
    {
        "Hall", "DoorA", "DoorB", "Gate"
    };
    public static readonly string[] SmallGateDamageLevel = new string[3]
    {
        "MeshA/",
        "MeshB/",
        "MeshC/"
    };
    public static readonly string[] LargeGateDamageLevel = new string[3]
    {
        "WallStateA",
        "WallStateB",
        "WallStateC"
    };
}
