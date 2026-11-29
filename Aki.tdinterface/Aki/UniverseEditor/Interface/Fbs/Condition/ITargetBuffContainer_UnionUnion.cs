using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ITargetBuffContainer_UnionUnion
{
	public ITargetBuffContainer_Union Type { get; set; }

	public object Value { get; set; }

	public ITargetBuffContainer_UnionUnion()
	{
		Type = ITargetBuffContainer_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITargetBuffContainerT AsITargetBuffContainer()
	{
		return As<ITargetBuffContainerT>();
	}

	public static ITargetBuffContainer_UnionUnion FromITargetBuffContainer(ITargetBuffContainerT _itargetbuffcontainer)
	{
		return new ITargetBuffContainer_UnionUnion
		{
			Type = ITargetBuffContainer_Union.ITargetBuffContainer,
			Value = _itargetbuffcontainer
		};
	}

	public IMonsterBuffContainerT AsIMonsterBuffContainer()
	{
		return As<IMonsterBuffContainerT>();
	}

	public static ITargetBuffContainer_UnionUnion FromIMonsterBuffContainer(IMonsterBuffContainerT _imonsterbuffcontainer)
	{
		return new ITargetBuffContainer_UnionUnion
		{
			Type = ITargetBuffContainer_Union.IMonsterBuffContainer,
			Value = _imonsterbuffcontainer
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITargetBuffContainer_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITargetBuffContainer_Union.ITargetBuffContainer => ITargetBuffContainer.Pack(builder, _o.AsITargetBuffContainer()).Value, 
			ITargetBuffContainer_Union.IMonsterBuffContainer => IMonsterBuffContainer.Pack(builder, _o.AsIMonsterBuffContainer()).Value, 
			_ => 0, 
		};
	}
}
