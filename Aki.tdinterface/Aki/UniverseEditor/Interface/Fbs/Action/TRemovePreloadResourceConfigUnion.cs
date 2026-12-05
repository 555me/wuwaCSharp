using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TRemovePreloadResourceConfigUnion
{
	public TRemovePreloadResourceConfig Type { get; set; }

	public object Value { get; set; }

	public TRemovePreloadResourceConfigUnion()
	{
		Type = TRemovePreloadResourceConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRemovePreloadFlowsT AsIRemovePreloadFlows()
	{
		return As<IRemovePreloadFlowsT>();
	}

	public static TRemovePreloadResourceConfigUnion FromIRemovePreloadFlows(IRemovePreloadFlowsT _iremovepreloadflows)
	{
		return new TRemovePreloadResourceConfigUnion
		{
			Type = TRemovePreloadResourceConfig.IRemovePreloadFlows,
			Value = _iremovepreloadflows
		};
	}

	public IRemovePreloadLinkResourceT AsIRemovePreloadLinkResource()
	{
		return As<IRemovePreloadLinkResourceT>();
	}

	public static TRemovePreloadResourceConfigUnion FromIRemovePreloadLinkResource(IRemovePreloadLinkResourceT _iremovepreloadlinkresource)
	{
		return new TRemovePreloadResourceConfigUnion
		{
			Type = TRemovePreloadResourceConfig.IRemovePreloadLinkResource,
			Value = _iremovepreloadlinkresource
		};
	}

	public IRemovePreloadResourcePhantomCharacterT AsIRemovePreloadResourcePhantomCharacter()
	{
		return As<IRemovePreloadResourcePhantomCharacterT>();
	}

	public static TRemovePreloadResourceConfigUnion FromIRemovePreloadResourcePhantomCharacter(IRemovePreloadResourcePhantomCharacterT _iremovepreloadresourcephantomcharacter)
	{
		return new TRemovePreloadResourceConfigUnion
		{
			Type = TRemovePreloadResourceConfig.IRemovePreloadResourcePhantomCharacter,
			Value = _iremovepreloadresourcephantomcharacter
		};
	}

	public IRemovePreloadResourceTrialCharacterT AsIRemovePreloadResourceTrialCharacter()
	{
		return As<IRemovePreloadResourceTrialCharacterT>();
	}

	public static TRemovePreloadResourceConfigUnion FromIRemovePreloadResourceTrialCharacter(IRemovePreloadResourceTrialCharacterT _iremovepreloadresourcetrialcharacter)
	{
		return new TRemovePreloadResourceConfigUnion
		{
			Type = TRemovePreloadResourceConfig.IRemovePreloadResourceTrialCharacter,
			Value = _iremovepreloadresourcetrialcharacter
		};
	}

	public static int Pack(FlatBufferBuilder builder, TRemovePreloadResourceConfigUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TRemovePreloadResourceConfig.IRemovePreloadFlows => IRemovePreloadFlows.Pack(builder, _o.AsIRemovePreloadFlows()).Value, 
			TRemovePreloadResourceConfig.IRemovePreloadLinkResource => IRemovePreloadLinkResource.Pack(builder, _o.AsIRemovePreloadLinkResource()).Value, 
			TRemovePreloadResourceConfig.IRemovePreloadResourcePhantomCharacter => IRemovePreloadResourcePhantomCharacter.Pack(builder, _o.AsIRemovePreloadResourcePhantomCharacter()).Value, 
			TRemovePreloadResourceConfig.IRemovePreloadResourceTrialCharacter => IRemovePreloadResourceTrialCharacter.Pack(builder, _o.AsIRemovePreloadResourceTrialCharacter()).Value, 
			_ => 0, 
		};
	}
}
