using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnableSubLevelTransitionType_UnionUnion
{
	public IEnableSubLevelTransitionType_Union Type { get; set; }

	public object Value { get; set; }

	public IEnableSubLevelTransitionType_UnionUnion()
	{
		Type = IEnableSubLevelTransitionType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEnableSubLevelTransitionTypeT AsIEnableSubLevelTransitionType()
	{
		return As<IEnableSubLevelTransitionTypeT>();
	}

	public static IEnableSubLevelTransitionType_UnionUnion FromIEnableSubLevelTransitionType(IEnableSubLevelTransitionTypeT _ienablesubleveltransitiontype)
	{
		return new IEnableSubLevelTransitionType_UnionUnion
		{
			Type = IEnableSubLevelTransitionType_Union.IEnableSubLevelTransitionType,
			Value = _ienablesubleveltransitiontype
		};
	}

	public IEnableSubLevelTransitionWithSceneCaptureT AsIEnableSubLevelTransitionWithSceneCapture()
	{
		return As<IEnableSubLevelTransitionWithSceneCaptureT>();
	}

	public static IEnableSubLevelTransitionType_UnionUnion FromIEnableSubLevelTransitionWithSceneCapture(IEnableSubLevelTransitionWithSceneCaptureT _ienablesubleveltransitionwithscenecapture)
	{
		return new IEnableSubLevelTransitionType_UnionUnion
		{
			Type = IEnableSubLevelTransitionType_Union.IEnableSubLevelTransitionWithSceneCapture,
			Value = _ienablesubleveltransitionwithscenecapture
		};
	}

	public static int Pack(FlatBufferBuilder builder, IEnableSubLevelTransitionType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IEnableSubLevelTransitionType_Union.IEnableSubLevelTransitionType => IEnableSubLevelTransitionType.Pack(builder, _o.AsIEnableSubLevelTransitionType()).Value, 
			IEnableSubLevelTransitionType_Union.IEnableSubLevelTransitionWithSceneCapture => IEnableSubLevelTransitionWithSceneCapture.Pack(builder, _o.AsIEnableSubLevelTransitionWithSceneCapture()).Value, 
			_ => 0, 
		};
	}
}
