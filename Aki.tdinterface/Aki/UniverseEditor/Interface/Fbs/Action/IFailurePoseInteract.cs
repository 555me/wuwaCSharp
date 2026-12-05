using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IFailurePoseInteract : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ELeisureInteract Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ELeisureInteract.CustomSkill;
			}
			return (ELeisureInteract)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Rot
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFailurePoseInteract GetRootAsIFailurePoseInteract(ByteBuffer _bb)
	{
		return GetRootAsIFailurePoseInteract(_bb, default);
	}

	public static IFailurePoseInteract GetRootAsIFailurePoseInteract(ByteBuffer _bb, IFailurePoseInteract obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFailurePoseInteract __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IFailurePoseInteract> CreateIFailurePoseInteract(FlatBufferBuilder builder, ELeisureInteract Type = ELeisureInteract.CustomSkill, Offset<IVectorInfo> RotOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRot(builder, RotOffset);
		AddType(builder, Type);
		return EndIFailurePoseInteract(builder);
	}

	public static void StartIFailurePoseInteract(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ELeisureInteract type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddRot(FlatBufferBuilder builder, Offset<IVectorInfo> rotOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, rotOffset.Value, 0);
	}

	public static Offset<IFailurePoseInteract> EndIFailurePoseInteract(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFailurePoseInteract>(builder.EndTable());
	}

	public IFailurePoseInteractT UnPack()
	{
		IFailurePoseInteractT failurePoseInteractT = new IFailurePoseInteractT();
		UnPackTo(failurePoseInteractT);
		return failurePoseInteractT;
	}

	public void UnPackTo(IFailurePoseInteractT _o)
	{
		_o.Type = Type;
		_o.Rot = (Rot.HasValue ? Rot.Value.UnPack() : null);
	}

	public static Offset<IFailurePoseInteract> Pack(FlatBufferBuilder builder, IFailurePoseInteractT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> rotOffset = ((_o.Rot == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Rot));
		return CreateIFailurePoseInteract(builder, _o.Type, rotOffset);
	}
}
