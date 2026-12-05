using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISetEntityTag : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityId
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

	public string GameplayTag
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public ESetEntityTagType SetType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ESetEntityTagType.Add;
			}
			return (ESetEntityTagType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float DelayTime
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public bool BeforeHide
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISetEntityTag GetRootAsISetEntityTag(ByteBuffer _bb)
	{
		return GetRootAsISetEntityTag(_bb, default);
	}

	public static ISetEntityTag GetRootAsISetEntityTag(ByteBuffer _bb, ISetEntityTag obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISetEntityTag __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetGameplayTagBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetGameplayTagArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<ISetEntityTag> CreateISetEntityTag(FlatBufferBuilder builder, int EntityId = 0, StringOffset GameplayTagOffset = default(StringOffset), ESetEntityTagType SetType = ESetEntityTagType.Add, float DelayTime = 0f, bool BeforeHide = false, byte NullMask = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddDelayTime(builder, DelayTime);
		AddGameplayTag(builder, GameplayTagOffset);
		AddEntityId(builder, EntityId);
		AddNullMask(builder, NullMask);
		AddBeforeHide(builder, BeforeHide);
		AddSetType(builder, SetType);
		return EndISetEntityTag(builder);
	}

	public static void StartISetEntityTag(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddGameplayTag(FlatBufferBuilder builder, StringOffset gameplayTagOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, gameplayTagOffset.Value, 0);
	}

	public static void AddSetType(FlatBufferBuilder builder, ESetEntityTagType setType)
	{
		builder.AddByte(2, (byte)setType, (byte)0);
	}

	public static void AddDelayTime(FlatBufferBuilder builder, float delayTime)
	{
		builder.AddFloat(3, delayTime, 0.0);
	}

	public static void AddBeforeHide(FlatBufferBuilder builder, bool beforeHide)
	{
		builder.AddBool(4, beforeHide, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<ISetEntityTag> EndISetEntityTag(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISetEntityTag>(builder.EndTable());
	}

	public ISetEntityTagT UnPack()
	{
		ISetEntityTagT setEntityTagT = new ISetEntityTagT();
		UnPackTo(setEntityTagT);
		return setEntityTagT;
	}

	public void UnPackTo(ISetEntityTagT _o)
	{
		_o.EntityId = EntityId;
		_o.GameplayTag = GameplayTag;
		_o.SetType = SetType;
		_o.DelayTime = DelayTime;
		_o.BeforeHide = BeforeHide;
		_o.NullMask = NullMask;
	}

	public static Offset<ISetEntityTag> Pack(FlatBufferBuilder builder, ISetEntityTagT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset gameplayTagOffset = ((_o.GameplayTag == null) ? default(StringOffset) : builder.CreateString(_o.GameplayTag));
		return CreateISetEntityTag(builder, _o.EntityId, gameplayTagOffset, _o.SetType, _o.DelayTime, _o.BeforeHide, _o.NullMask);
	}
}
