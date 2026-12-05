using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IBlendFunction : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EViewTargetBlendFunction Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EViewTargetBlendFunction.Linear;
			}
			return (EViewTargetBlendFunction)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float BlendExp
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

	public string CurveAsset
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBlendFunction GetRootAsIBlendFunction(ByteBuffer _bb)
	{
		return GetRootAsIBlendFunction(_bb, default);
	}

	public static IBlendFunction GetRootAsIBlendFunction(ByteBuffer _bb, IBlendFunction obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBlendFunction __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetCurveAssetBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetCurveAssetArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public static Offset<IBlendFunction> CreateIBlendFunction(FlatBufferBuilder builder, EViewTargetBlendFunction Type = EViewTargetBlendFunction.Linear, float BlendExp = 0f, StringOffset CurveAssetOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddCurveAsset(builder, CurveAssetOffset);
		AddBlendExp(builder, BlendExp);
		AddType(builder, Type);
		return EndIBlendFunction(builder);
	}

	public static void StartIBlendFunction(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EViewTargetBlendFunction type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBlendExp(FlatBufferBuilder builder, float blendExp)
	{
		builder.AddFloat(1, blendExp, 0.0);
	}

	public static void AddCurveAsset(FlatBufferBuilder builder, StringOffset curveAssetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, curveAssetOffset.Value, 0);
	}

	public static Offset<IBlendFunction> EndIBlendFunction(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBlendFunction>(builder.EndTable());
	}

	public IBlendFunctionT UnPack()
	{
		IBlendFunctionT blendFunctionT = new IBlendFunctionT();
		UnPackTo(blendFunctionT);
		return blendFunctionT;
	}

	public void UnPackTo(IBlendFunctionT _o)
	{
		_o.Type = Type;
		_o.BlendExp = BlendExp;
		_o.CurveAsset = CurveAsset;
	}

	public static Offset<IBlendFunction> Pack(FlatBufferBuilder builder, IBlendFunctionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset curveAssetOffset = ((_o.CurveAsset == null) ? default(StringOffset) : builder.CreateString(_o.CurveAsset));
		return CreateIBlendFunction(builder, _o.Type, _o.BlendExp, curveAssetOffset);
	}
}
