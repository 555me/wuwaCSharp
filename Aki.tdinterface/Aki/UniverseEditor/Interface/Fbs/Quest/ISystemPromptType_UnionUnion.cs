using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ISystemPromptType_UnionUnion
{
	public ISystemPromptType_Union Type { get; set; }

	public object Value { get; set; }

	public ISystemPromptType_UnionUnion()
	{
		Type = ISystemPromptType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ISystemPromptTypeT AsISystemPromptType()
	{
		return As<ISystemPromptTypeT>();
	}

	public static ISystemPromptType_UnionUnion FromISystemPromptType(ISystemPromptTypeT _isystemprompttype)
	{
		return new ISystemPromptType_UnionUnion
		{
			Type = ISystemPromptType_Union.ISystemPromptType,
			Value = _isystemprompttype
		};
	}

	public IAreaNameSystemPromptT AsIAreaNameSystemPrompt()
	{
		return As<IAreaNameSystemPromptT>();
	}

	public static ISystemPromptType_UnionUnion FromIAreaNameSystemPrompt(IAreaNameSystemPromptT _iareanamesystemprompt)
	{
		return new ISystemPromptType_UnionUnion
		{
			Type = ISystemPromptType_Union.IAreaNameSystemPrompt,
			Value = _iareanamesystemprompt
		};
	}

	public static int Pack(FlatBufferBuilder builder, ISystemPromptType_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ISystemPromptType_Union.ISystemPromptType => ISystemPromptType.Pack(builder, _o.AsISystemPromptType()).Value, 
			ISystemPromptType_Union.IAreaNameSystemPrompt => IAreaNameSystemPrompt.Pack(builder, _o.AsIAreaNameSystemPrompt()).Value, 
			_ => 0, 
		};
	}
}
