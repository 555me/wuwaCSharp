using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct ITwoDimensionTransform : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IVector2? Position
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IVector2).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float Rotation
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

	public static ITwoDimensionTransform GetRootAsITwoDimensionTransform(ByteBuffer _bb)
	{
		return GetRootAsITwoDimensionTransform(_bb, default);
	}

	public static ITwoDimensionTransform GetRootAsITwoDimensionTransform(ByteBuffer _bb, ITwoDimensionTransform obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITwoDimensionTransform __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITwoDimensionTransform> CreateITwoDimensionTransform(FlatBufferBuilder builder, Offset<IVector2> PositionOffset = default(Offset<IVector2>), float Rotation = 0f)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddRotation(builder, Rotation);
		AddPosition(builder, PositionOffset);
		return EndITwoDimensionTransform(builder);
	}

	public static void StartITwoDimensionTransform(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddPosition(FlatBufferBuilder builder, Offset<IVector2> positionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, positionOffset.Value, 0);
	}

	public static void AddRotation(FlatBufferBuilder builder, float rotation)
	{
		builder.AddFloat(1, rotation, 0.0);
	}

	public static Offset<ITwoDimensionTransform> EndITwoDimensionTransform(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITwoDimensionTransform>(builder.EndTable());
	}

	public ITwoDimensionTransformT UnPack()
	{
		ITwoDimensionTransformT twoDimensionTransformT = new ITwoDimensionTransformT();
		UnPackTo(twoDimensionTransformT);
		return twoDimensionTransformT;
	}

	public void UnPackTo(ITwoDimensionTransformT _o)
	{
		_o.Position = (Position.HasValue ? Position.Value.UnPack() : null);
		_o.Rotation = Rotation;
	}

	public static Offset<ITwoDimensionTransform> Pack(FlatBufferBuilder builder, ITwoDimensionTransformT _o)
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
		Offset<IVector2> positionOffset = ((_o.Position == null) ? default(Offset<IVector2>) : IVector2.Pack(builder, _o.Position));
		return CreateITwoDimensionTransform(builder, positionOffset, _o.Rotation);
	}
}
