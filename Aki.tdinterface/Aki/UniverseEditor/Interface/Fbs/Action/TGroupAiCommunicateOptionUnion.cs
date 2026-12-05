using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TGroupAiCommunicateOptionUnion
{
	public TGroupAiCommunicateOption Type { get; set; }

	public object Value { get; set; }

	public TGroupAiCommunicateOptionUnion()
	{
		Type = TGroupAiCommunicateOption.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IGroupAiCommunicateAddTagT AsIGroupAiCommunicateAddTag()
	{
		return As<IGroupAiCommunicateAddTagT>();
	}

	public static TGroupAiCommunicateOptionUnion FromIGroupAiCommunicateAddTag(IGroupAiCommunicateAddTagT _igroupaicommunicateaddtag)
	{
		return new TGroupAiCommunicateOptionUnion
		{
			Type = TGroupAiCommunicateOption.IGroupAiCommunicateAddTag,
			Value = _igroupaicommunicateaddtag
		};
	}

	public IGroupAiCommunicateRemoveTagT AsIGroupAiCommunicateRemoveTag()
	{
		return As<IGroupAiCommunicateRemoveTagT>();
	}

	public static TGroupAiCommunicateOptionUnion FromIGroupAiCommunicateRemoveTag(IGroupAiCommunicateRemoveTagT _igroupaicommunicateremovetag)
	{
		return new TGroupAiCommunicateOptionUnion
		{
			Type = TGroupAiCommunicateOption.IGroupAiCommunicateRemoveTag,
			Value = _igroupaicommunicateremovetag
		};
	}

	public static int Pack(FlatBufferBuilder builder, TGroupAiCommunicateOptionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TGroupAiCommunicateOption.IGroupAiCommunicateAddTag => IGroupAiCommunicateAddTag.Pack(builder, _o.AsIGroupAiCommunicateAddTag()).Value, 
			TGroupAiCommunicateOption.IGroupAiCommunicateRemoveTag => IGroupAiCommunicateRemoveTag.Pack(builder, _o.AsIGroupAiCommunicateRemoveTag()).Value, 
			_ => 0, 
		};
	}
}
