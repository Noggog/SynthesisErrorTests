using Mutagen.Bethesda.Synthesis.Settings;

namespace SynthesisErrorTests;

public enum ErrorType
{
    AccessDenied,
    CompressionFailure,
    CscCrash,
    DotNetRuntimeMissing,
    LibraryVersionMismatch,
    Mo2BuildError,
    Mo2InsideMo2Folder,
    ReferencedModMissing,
    TooManyMasters,
}

public class Settings
{
    [SynthesisSettingName("Error Type")]
    [SynthesisTooltip("Which error scenario to trigger when running the patcher")]
    public ErrorType ErrorType = ErrorType.AccessDenied;
}
