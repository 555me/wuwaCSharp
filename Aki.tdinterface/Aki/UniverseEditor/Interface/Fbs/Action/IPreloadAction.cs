using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPreloadAction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TPreloadObjectTypeConfig PreloadObjectTypeType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TPreloadObjectTypeConfig.NONE;
			}
			return (TPreloadObjectTypeConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPreloadAction GetRootAsIPreloadAction(ByteBuffer _bb)
	{
		return GetRootAsIPreloadAction(_bb, default);
	}

	public static IPreloadAction GetRootAsIPreloadAction(ByteBuffer _bb, IPreloadAction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPreloadAction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? PreloadObjectType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPreloadFlows PreloadObjectTypeAsIPreloadFlows()
	{
		return this.PreloadObjectType<IPreloadFlows>().Value;
	}

	public IPreloadLinkResource PreloadObjectTypeAsIPreloadLinkResource()
	{
		return this.PreloadObjectType<IPreloadLinkResource>().Value;
	}

	public IPreloadMp4s PreloadObjectTypeAsIPreloadMp4s()
	{
		return this.PreloadObjectType<IPreloadMp4s>().Value;
	}

	public IPreloadPhantomCharacterForSkill PreloadObjectTypeAsIPreloadPhantomCharacterForSkill()
	{
		return this.PreloadObjectType<IPreloadPhantomCharacterForSkill>().Value;
	}

	public IPreloadTrialCharacterForSkill PreloadObjectTypeAsIPreloadTrialCharacterForSkill()
	{
		return this.PreloadObjectType<IPreloadTrialCharacterForSkill>().Value;
	}

	public static Offset<IPreloadAction> CreateIPreloadAction(FlatBufferBuilder builder, TPreloadObjectTypeConfig PreloadObjectType_type = TPreloadObjectTypeConfig.NONE, int PreloadObjectTypeOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPreloadObjectType(builder, PreloadObjectTypeOffset);
		AddPreloadObjectTypeType(builder, PreloadObjectType_type);
		return EndIPreloadAction(builder);
	}

	public static void StartIPreloadAction(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddPreloadObjectTypeType(FlatBufferBuilder builder, TPreloadObjectTypeConfig preloadObjectTypeType)
	{
		builder.AddByte(0, (byte)preloadObjectTypeType, (byte)0);
	}

	public static void AddPreloadObjectType(FlatBufferBuilder builder, int preloadObjectTypeOffset)
	{
		builder.AddOffset(1, preloadObjectTypeOffset, 0);
	}

	public static Offset<IPreloadAction> EndIPreloadAction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPreloadAction>(builder.EndTable());
	}

	public IPreloadActionT UnPack()
	{
		IPreloadActionT preloadActionT = new IPreloadActionT();
		UnPackTo(preloadActionT);
		return preloadActionT;
	}

	public void UnPackTo(IPreloadActionT _o)
	{
		_o.PreloadObjectType = new TPreloadObjectTypeConfigUnion();
		_o.PreloadObjectType.Type = PreloadObjectTypeType;
		switch (PreloadObjectTypeType)
		{
		case TPreloadObjectTypeConfig.IPreloadFlows:
			_o.PreloadObjectType.Value = (this.PreloadObjectType<IPreloadFlows>().HasValue ? this.PreloadObjectType<IPreloadFlows>().Value.UnPack() : null);
			break;
		case TPreloadObjectTypeConfig.IPreloadLinkResource:
			_o.PreloadObjectType.Value = (this.PreloadObjectType<IPreloadLinkResource>().HasValue ? this.PreloadObjectType<IPreloadLinkResource>().Value.UnPack() : null);
			break;
		case TPreloadObjectTypeConfig.IPreloadMp4s:
			_o.PreloadObjectType.Value = (this.PreloadObjectType<IPreloadMp4s>().HasValue ? this.PreloadObjectType<IPreloadMp4s>().Value.UnPack() : null);
			break;
		case TPreloadObjectTypeConfig.IPreloadPhantomCharacterForSkill:
			_o.PreloadObjectType.Value = (this.PreloadObjectType<IPreloadPhantomCharacterForSkill>().HasValue ? this.PreloadObjectType<IPreloadPhantomCharacterForSkill>().Value.UnPack() : null);
			break;
		case TPreloadObjectTypeConfig.IPreloadTrialCharacterForSkill:
			_o.PreloadObjectType.Value = (this.PreloadObjectType<IPreloadTrialCharacterForSkill>().HasValue ? this.PreloadObjectType<IPreloadTrialCharacterForSkill>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IPreloadAction> Pack(FlatBufferBuilder builder, IPreloadActionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TPreloadObjectTypeConfig preloadObjectType_type = ((_o.PreloadObjectType != null) ? _o.PreloadObjectType.Type : TPreloadObjectTypeConfig.NONE);
		int preloadObjectTypeOffset = ((_o.PreloadObjectType != null) ? TPreloadObjectTypeConfigUnion.Pack(builder, _o.PreloadObjectType) : 0);
		return CreateIPreloadAction(builder, preloadObjectType_type, preloadObjectTypeOffset);
	}
}
