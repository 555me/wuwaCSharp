using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRemovePreloadResourceCharacterType_UnionUnion
{
	public IRemovePreloadResourceCharacterType_Union Type { get; set; }

	public object Value { get; set; }

	public IRemovePreloadResourceCharacterType_UnionUnion()
	{
		Type = IRemovePreloadResourceCharacterType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRemovePreloadResourceCharacterTypeT AsIRemovePreloadResourceCharacterType()
	{
		return As<IRemovePreloadResourceCharacterTypeT>();
	}

	public static IRemovePreloadResourceCharacterType_UnionUnion FromIRemovePreloadResourceCharacterType(IRemovePreloadResourceCharacterTypeT _iremovepreloadresourcecharactertype)
	{
		return new IRemovePreloadResourceCharacterType_UnionUnion
		{
			Type = IRemovePreloadResourceCharacterType_Union.IRemovePreloadResourceCharacterType,
			Value = _iremovepreloadresourcecharactertype
		};
	}

	public IRemovePreloadResourceTrialCharacterT AsIRemovePreloadResourceTrialCharacter()
	{
		return As<IRemovePreloadResourceTrialCharacterT>();
	}

	public static IRemovePreloadResourceCharacterType_UnionUnion FromIRemovePreloadResourceTrialCharacter(IRemovePreloadResourceTrialCharacterT _iremovepreloadresourcetrialcharacter)
	{
		return new IRemovePreloadResourceCharacterType_UnionUnion
		{
			Type = IRemovePreloadResourceCharacterType_Union.IRemovePreloadResourceTrialCharacter,
			Value = _iremovepreloadresourcetrialcharacter
		};
	}

	public IRemovePreloadFlowsT AsIRemovePreloadFlows()
	{
		return As<IRemovePreloadFlowsT>();
	}

	public static IRemovePreloadResourceCharacterType_UnionUnion FromIRemovePreloadFlows(IRemovePreloadFlowsT _iremovepreloadflows)
	{
		return new IRemovePreloadResourceCharacterType_UnionUnion
		{
			Type = IRemovePreloadResourceCharacterType_Union.IRemovePreloadFlows,
			Value = _iremovepreloadflows
		};
	}

	public IRemovePreloadResourcePhantomCharacterT AsIRemovePreloadResourcePhantomCharacter()
	{
		return As<IRemovePreloadResourcePhantomCharacterT>();
	}

	public static IRemovePreloadResourceCharacterType_UnionUnion FromIRemovePreloadResourcePhantomCharacter(IRemovePreloadResourcePhantomCharacterT _iremovepreloadresourcephantomcharacter)
	{
		return new IRemovePreloadResourceCharacterType_UnionUnion
		{
			Type = IRemovePreloadResourceCharacterType_Union.IRemovePreloadResourcePhantomCharacter,
			Value = _iremovepreloadresourcephantomcharacter
		};
	}

	public IRemovePreloadLinkResourceT AsIRemovePreloadLinkResource()
	{
		return As<IRemovePreloadLinkResourceT>();
	}

	public static IRemovePreloadResourceCharacterType_UnionUnion FromIRemovePreloadLinkResource(IRemovePreloadLinkResourceT _iremovepreloadlinkresource)
	{
		return new IRemovePreloadResourceCharacterType_UnionUnion
		{
			Type = IRemovePreloadResourceCharacterType_Union.IRemovePreloadLinkResource,
			Value = _iremovepreloadlinkresource
		};
	}

	public static int Pack(FlatBufferBuilder builder, IRemovePreloadResourceCharacterType_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IRemovePreloadResourceCharacterType_Union.IRemovePreloadResourceCharacterType => IRemovePreloadResourceCharacterType.Pack(builder, _o.AsIRemovePreloadResourceCharacterType()).Value, 
			IRemovePreloadResourceCharacterType_Union.IRemovePreloadResourceTrialCharacter => IRemovePreloadResourceTrialCharacter.Pack(builder, _o.AsIRemovePreloadResourceTrialCharacter()).Value, 
			IRemovePreloadResourceCharacterType_Union.IRemovePreloadFlows => IRemovePreloadFlows.Pack(builder, _o.AsIRemovePreloadFlows()).Value, 
			IRemovePreloadResourceCharacterType_Union.IRemovePreloadResourcePhantomCharacter => IRemovePreloadResourcePhantomCharacter.Pack(builder, _o.AsIRemovePreloadResourcePhantomCharacter()).Value, 
			IRemovePreloadResourceCharacterType_Union.IRemovePreloadLinkResource => IRemovePreloadLinkResource.Pack(builder, _o.AsIRemovePreloadLinkResource()).Value, 
			_ => 0, 
		};
	}
}
