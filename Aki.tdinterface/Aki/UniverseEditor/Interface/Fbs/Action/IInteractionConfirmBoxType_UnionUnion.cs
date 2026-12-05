using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IInteractionConfirmBoxType_UnionUnion
{
	public IInteractionConfirmBoxType_Union Type { get; set; }

	public object Value { get; set; }

	public IInteractionConfirmBoxType_UnionUnion()
	{
		Type = IInteractionConfirmBoxType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IInteractionConfirmBoxTypeT AsIInteractionConfirmBoxType()
	{
		return As<IInteractionConfirmBoxTypeT>();
	}

	public static IInteractionConfirmBoxType_UnionUnion FromIInteractionConfirmBoxType(IInteractionConfirmBoxTypeT _iinteractionconfirmboxtype)
	{
		return new IInteractionConfirmBoxType_UnionUnion
		{
			Type = IInteractionConfirmBoxType_Union.IInteractionConfirmBoxType,
			Value = _iinteractionconfirmboxtype
		};
	}

	public ICommonConfirmBoxT AsICommonConfirmBox()
	{
		return As<ICommonConfirmBoxT>();
	}

	public static IInteractionConfirmBoxType_UnionUnion FromICommonConfirmBox(ICommonConfirmBoxT _icommonconfirmbox)
	{
		return new IInteractionConfirmBoxType_UnionUnion
		{
			Type = IInteractionConfirmBoxType_Union.ICommonConfirmBox,
			Value = _icommonconfirmbox
		};
	}

	public IHonamiStoryCorruptedChestConfirmBoxT AsIHonamiStoryCorruptedChestConfirmBox()
	{
		return As<IHonamiStoryCorruptedChestConfirmBoxT>();
	}

	public static IInteractionConfirmBoxType_UnionUnion FromIHonamiStoryCorruptedChestConfirmBox(IHonamiStoryCorruptedChestConfirmBoxT _ihonamistorycorruptedchestconfirmbox)
	{
		return new IInteractionConfirmBoxType_UnionUnion
		{
			Type = IInteractionConfirmBoxType_Union.IHonamiStoryCorruptedChestConfirmBox,
			Value = _ihonamistorycorruptedchestconfirmbox
		};
	}

	public IHonamiStoryEvacuateConfirmBoxT AsIHonamiStoryEvacuateConfirmBox()
	{
		return As<IHonamiStoryEvacuateConfirmBoxT>();
	}

	public static IInteractionConfirmBoxType_UnionUnion FromIHonamiStoryEvacuateConfirmBox(IHonamiStoryEvacuateConfirmBoxT _ihonamistoryevacuateconfirmbox)
	{
		return new IInteractionConfirmBoxType_UnionUnion
		{
			Type = IInteractionConfirmBoxType_Union.IHonamiStoryEvacuateConfirmBox,
			Value = _ihonamistoryevacuateconfirmbox
		};
	}

	public static int Pack(FlatBufferBuilder builder, IInteractionConfirmBoxType_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IInteractionConfirmBoxType_Union.IInteractionConfirmBoxType => IInteractionConfirmBoxType.Pack(builder, _o.AsIInteractionConfirmBoxType()).Value, 
			IInteractionConfirmBoxType_Union.ICommonConfirmBox => ICommonConfirmBox.Pack(builder, _o.AsICommonConfirmBox()).Value, 
			IInteractionConfirmBoxType_Union.IHonamiStoryCorruptedChestConfirmBox => IHonamiStoryCorruptedChestConfirmBox.Pack(builder, _o.AsIHonamiStoryCorruptedChestConfirmBox()).Value, 
			IInteractionConfirmBoxType_Union.IHonamiStoryEvacuateConfirmBox => IHonamiStoryEvacuateConfirmBox.Pack(builder, _o.AsIHonamiStoryEvacuateConfirmBox()).Value, 
			_ => 0, 
		};
	}
}
