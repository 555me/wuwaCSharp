using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IInteractStylePanorama : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EInteractStyleType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EInteractStyleType.Panorama;
			}
			return (EInteractStyleType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? TargetPos
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int TriggerRange
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int TriggerAngle
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int ProtectRange
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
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

	public static IInteractStylePanorama GetRootAsIInteractStylePanorama(ByteBuffer _bb)
	{
		return GetRootAsIInteractStylePanorama(_bb, default);
	}

	public static IInteractStylePanorama GetRootAsIInteractStylePanorama(ByteBuffer _bb, IInteractStylePanorama obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IInteractStylePanorama __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IInteractStylePanorama> CreateIInteractStylePanorama(FlatBufferBuilder builder, EInteractStyleType Type = EInteractStyleType.Panorama, Offset<IVectorInfo> TargetPosOffset = default(Offset<IVectorInfo>), int TriggerRange = 0, int TriggerAngle = 0, int ProtectRange = 0, byte NullMask = 0)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddProtectRange(builder, ProtectRange);
		AddTriggerAngle(builder, TriggerAngle);
		AddTriggerRange(builder, TriggerRange);
		AddTargetPos(builder, TargetPosOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIInteractStylePanorama(builder);
	}

	public static void StartIInteractStylePanorama(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, EInteractStyleType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetPos(FlatBufferBuilder builder, Offset<IVectorInfo> targetPosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, targetPosOffset.Value, 0);
	}

	public static void AddTriggerRange(FlatBufferBuilder builder, int triggerRange)
	{
		builder.AddInt(2, triggerRange, 0);
	}

	public static void AddTriggerAngle(FlatBufferBuilder builder, int triggerAngle)
	{
		builder.AddInt(3, triggerAngle, 0);
	}

	public static void AddProtectRange(FlatBufferBuilder builder, int protectRange)
	{
		builder.AddInt(4, protectRange, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IInteractStylePanorama> EndIInteractStylePanorama(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IInteractStylePanorama>(builder.EndTable());
	}

	public IInteractStylePanoramaT UnPack()
	{
		IInteractStylePanoramaT interactStylePanoramaT = new IInteractStylePanoramaT();
		UnPackTo(interactStylePanoramaT);
		return interactStylePanoramaT;
	}

	public void UnPackTo(IInteractStylePanoramaT _o)
	{
		_o.Type = Type;
		_o.TargetPos = (TargetPos.HasValue ? TargetPos.Value.UnPack() : null);
		_o.TriggerRange = TriggerRange;
		_o.TriggerAngle = TriggerAngle;
		_o.ProtectRange = ProtectRange;
		_o.NullMask = NullMask;
	}

	public static Offset<IInteractStylePanorama> Pack(FlatBufferBuilder builder, IInteractStylePanoramaT _o)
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
		Offset<IVectorInfo> targetPosOffset = ((_o.TargetPos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.TargetPos));
		return CreateIInteractStylePanorama(builder, _o.Type, targetPosOffset, _o.TriggerRange, _o.TriggerAngle, _o.ProtectRange, _o.NullMask);
	}
}
