using Il2CppInterop.Runtime.InteropTypes;

namespace DualSideDoorBreach
{
    internal static class GameRef
    {
        public static bool Same(Il2CppObjectBase left, Il2CppObjectBase right)
        {
            if (ReferenceEquals(left, null) || ReferenceEquals(right, null))
                return ReferenceEquals(left, right);

            return left.Pointer == right.Pointer;
        }
    }
}
