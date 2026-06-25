namespace BesprechungsraumManagementSystem.Services
{
    public class PasswordHasherParameters
    {
        public const int DefaultIterations = 4;
        public const int DefaultMemorySize = 64 * 1024;
        public const int DefaultParallelism = 1;
        public const int DefaultHashLength = 32;

        public const int IterationsIndex = 0;
        public const int MemorySizeIndex = 1;
        public const int ParallelismIndex = 2;
        public const int HashLengthIndex = 3;
        public const int SaltIndex = 4;
        public const int HashIndex = 5;
        public const int ExpectedPartsLength = 6;
    }
}
