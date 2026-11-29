using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IStartRotationConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IVectorInfo? TargetRotation
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float AngularSpeed
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IStartRotationConfig GetRootAsIStartRotationConfig(ByteBuffer _bb)
	{
		return GetRootAsIStartRotationConfig(_bb, default);
	}

	public static IStartRotationConfig GetRootAsIStartRotationConfig(ByteBuffer _bb, IStartRotationConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStartRotationConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IStartRotationConfig> CreateIStartRotationConfig(FlatBufferBuilder builder, Offset<IVectorInfo> TargetRotationOffset = default(Offset<IVectorInfo>), float AngularSpeed = 0f)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddAngularSpeed(builder, AngularSpeed);
		AddTargetRotation(builder, TargetRotationOffset);
		return EndIStartRotationConfig(builder);
	}

	public static void StartIStartRotationConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddTargetRotation(FlatBufferBuilder builder, Offset<IVectorInfo> targetRotationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, targetRotationOffset.Value, 0);
	}

	public static void AddAngularSpeed(FlatBufferBuilder builder, float angularSpeed)
	{
		builder.AddFloat(1, angularSpeed, 0.0);
	}

	public static Offset<IStartRotationConfig> EndIStartRotationConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IStartRotationConfig>(builder.EndTable());
	}

	public IStartRotationConfigT UnPack()
	{
		IStartRotationConfigT startRotationConfigT = new IStartRotationConfigT();
		UnPackTo(startRotationConfigT);
		return startRotationConfigT;
	}

	public void UnPackTo(IStartRotationConfigT _o)
	{
		_o.TargetRotation = (TargetRotation.HasValue ? TargetRotation.Value.UnPack() : null);
		_o.AngularSpeed = AngularSpeed;
	}

	public static Offset<IStartRotationConfig> Pack(FlatBufferBuilder builder, IStartRotationConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> targetRotationOffset = ((_o.TargetRotation == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.TargetRotation));
		return CreateIStartRotationConfig(builder, targetRotationOffset, _o.AngularSpeed);
	}
}
