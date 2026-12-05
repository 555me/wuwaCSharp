using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICharacterLookAt : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int CharEntityId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public TCharacterLookAtData TargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TCharacterLookAtData.NONE;
			}
			return (TCharacterLookAtData)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICharacterLookAt GetRootAsICharacterLookAt(ByteBuffer _bb)
	{
		return GetRootAsICharacterLookAt(_bb, default);
	}

	public static ICharacterLookAt GetRootAsICharacterLookAt(ByteBuffer _bb, ICharacterLookAt obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICharacterLookAt __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Target<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICharacterLookAtEmptyData TargetAsICharacterLookAtEmptyData()
	{
		return this.Target<ICharacterLookAtEmptyData>().Value;
	}

	public ICharacterLookAtEntityData TargetAsICharacterLookAtEntityData()
	{
		return this.Target<ICharacterLookAtEntityData>().Value;
	}

	public ICharacterLookAtPlayerData TargetAsICharacterLookAtPlayerData()
	{
		return this.Target<ICharacterLookAtPlayerData>().Value;
	}

	public ICharacterLookAtPositionData TargetAsICharacterLookAtPositionData()
	{
		return this.Target<ICharacterLookAtPositionData>().Value;
	}

	public ICharacterLookAtUnlockData TargetAsICharacterLookAtUnlockData()
	{
		return this.Target<ICharacterLookAtUnlockData>().Value;
	}

	public static Offset<ICharacterLookAt> CreateICharacterLookAt(FlatBufferBuilder builder, int CharEntityId = 0, TCharacterLookAtData Target_type = TCharacterLookAtData.NONE, int TargetOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTarget(builder, TargetOffset);
		AddCharEntityId(builder, CharEntityId);
		AddTargetType(builder, Target_type);
		return EndICharacterLookAt(builder);
	}

	public static void StartICharacterLookAt(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddCharEntityId(FlatBufferBuilder builder, int charEntityId)
	{
		builder.AddInt(0, charEntityId, 0);
	}

	public static void AddTargetType(FlatBufferBuilder builder, TCharacterLookAtData targetType)
	{
		builder.AddByte(1, (byte)targetType, (byte)0);
	}

	public static void AddTarget(FlatBufferBuilder builder, int targetOffset)
	{
		builder.AddOffset(2, targetOffset, 0);
	}

	public static Offset<ICharacterLookAt> EndICharacterLookAt(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICharacterLookAt>(builder.EndTable());
	}

	public ICharacterLookAtT UnPack()
	{
		ICharacterLookAtT characterLookAtT = new ICharacterLookAtT();
		UnPackTo(characterLookAtT);
		return characterLookAtT;
	}

	public void UnPackTo(ICharacterLookAtT _o)
	{
		_o.CharEntityId = CharEntityId;
		_o.Target = new TCharacterLookAtDataUnion();
		_o.Target.Type = TargetType;
		switch (TargetType)
		{
		case TCharacterLookAtData.ICharacterLookAtEmptyData:
			_o.Target.Value = (this.Target<ICharacterLookAtEmptyData>().HasValue ? this.Target<ICharacterLookAtEmptyData>().Value.UnPack() : null);
			break;
		case TCharacterLookAtData.ICharacterLookAtEntityData:
			_o.Target.Value = (this.Target<ICharacterLookAtEntityData>().HasValue ? this.Target<ICharacterLookAtEntityData>().Value.UnPack() : null);
			break;
		case TCharacterLookAtData.ICharacterLookAtPlayerData:
			_o.Target.Value = (this.Target<ICharacterLookAtPlayerData>().HasValue ? this.Target<ICharacterLookAtPlayerData>().Value.UnPack() : null);
			break;
		case TCharacterLookAtData.ICharacterLookAtPositionData:
			_o.Target.Value = (this.Target<ICharacterLookAtPositionData>().HasValue ? this.Target<ICharacterLookAtPositionData>().Value.UnPack() : null);
			break;
		case TCharacterLookAtData.ICharacterLookAtUnlockData:
			_o.Target.Value = (this.Target<ICharacterLookAtUnlockData>().HasValue ? this.Target<ICharacterLookAtUnlockData>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ICharacterLookAt> Pack(FlatBufferBuilder builder, ICharacterLookAtT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TCharacterLookAtData target_type = ((_o.Target != null) ? _o.Target.Type : TCharacterLookAtData.NONE);
		int targetOffset = ((_o.Target != null) ? TCharacterLookAtDataUnion.Pack(builder, _o.Target) : 0);
		return CreateICharacterLookAt(builder, _o.CharEntityId, target_type, targetOffset);
	}
}
