using System;
using System.Collections.Generic;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPhotographConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int PhotoTargetsLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public IPhotographPlayerPerform? PlayerPerform
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPhotographPlayerPerform).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IPhotographCameraParams? CameraParams
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IPhotographCameraParams).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static IPhotographConfig GetRootAsIPhotographConfig(ByteBuffer _bb)
	{
		return GetRootAsIPhotographConfig(_bb, default);
	}

	public static IPhotographConfig GetRootAsIPhotographConfig(ByteBuffer _bb, IPhotographConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPhotographConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int PhotoTargets(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public Span<int> GetPhotoTargetsBytes()
	{
		return __p.__vector_as_span<int>(4, 4);
	}

	public int[] GetPhotoTargetsArray()
	{
		return __p.__vector_as_array<int>(4);
	}

	public static Offset<IPhotographConfig> CreateIPhotographConfig(FlatBufferBuilder builder, VectorOffset PhotoTargetsOffset = default(VectorOffset), Offset<IPhotographPlayerPerform> PlayerPerformOffset = default(Offset<IPhotographPlayerPerform>), Offset<IPhotographCameraParams> CameraParamsOffset = default(Offset<IPhotographCameraParams>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddCameraParams(builder, CameraParamsOffset);
		AddPlayerPerform(builder, PlayerPerformOffset);
		AddPhotoTargets(builder, PhotoTargetsOffset);
		AddNullMask(builder, NullMask);
		return EndIPhotographConfig(builder);
	}

	public static void StartIPhotographConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddPhotoTargets(FlatBufferBuilder builder, VectorOffset photoTargetsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, photoTargetsOffset.Value, 0);
	}

	public static VectorOffset CreatePhotoTargetsVector(FlatBufferBuilder builder, int[] data)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		for (int num = data.Length - 1; num >= 0; num--)
		{
			builder.AddInt(data[num]);
		}
		return builder.EndVector();
	}

	public static VectorOffset CreatePhotoTargetsVectorBlock(FlatBufferBuilder builder, int[] data)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Length, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePhotoTargetsVectorBlock(FlatBufferBuilder builder, ArraySegment<int> data)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(4, data.Count, 4);
		builder.Add<int>(data);
		return builder.EndVector();
	}

	public static VectorOffset CreatePhotoTargetsVectorBlock(FlatBufferBuilder builder, nint dataPtr, int sizeInBytes)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		builder.StartVector(1, sizeInBytes, 1);
		builder.Add<int>(dataPtr, sizeInBytes);
		return builder.EndVector();
	}

	public static void StartPhotoTargetsVector(FlatBufferBuilder builder, int numElems)
	{
		builder.StartVector(4, numElems, 4);
	}

	public static void AddPlayerPerform(FlatBufferBuilder builder, Offset<IPhotographPlayerPerform> playerPerformOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, playerPerformOffset.Value, 0);
	}

	public static void AddCameraParams(FlatBufferBuilder builder, Offset<IPhotographCameraParams> cameraParamsOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, cameraParamsOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IPhotographConfig> EndIPhotographConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPhotographConfig>(builder.EndTable());
	}

	public IPhotographConfigT UnPack()
	{
		IPhotographConfigT photographConfigT = new IPhotographConfigT();
		UnPackTo(photographConfigT);
		return photographConfigT;
	}

	public void UnPackTo(IPhotographConfigT _o)
	{
		_o.PhotoTargets = new List<int>();
		for (int i = 0; i < PhotoTargetsLength; i++)
		{
			_o.PhotoTargets.Add(PhotoTargets(i));
		}
		_o.PlayerPerform = (PlayerPerform.HasValue ? PlayerPerform.Value.UnPack() : null);
		_o.CameraParams = (CameraParams.HasValue ? CameraParams.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IPhotographConfig> Pack(FlatBufferBuilder builder, IPhotographConfigT _o)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		VectorOffset photoTargetsOffset = default;
		if (_o.PhotoTargets != null)
		{
			int[] data = _o.PhotoTargets.ToArray();
			photoTargetsOffset = CreatePhotoTargetsVector(builder, data);
		}
		Offset<IPhotographPlayerPerform> playerPerformOffset = ((_o.PlayerPerform == null) ? default(Offset<IPhotographPlayerPerform>) : IPhotographPlayerPerform.Pack(builder, _o.PlayerPerform));
		Offset<IPhotographCameraParams> cameraParamsOffset = ((_o.CameraParams == null) ? default(Offset<IPhotographCameraParams>) : IPhotographCameraParams.Pack(builder, _o.CameraParams));
		return CreateIPhotographConfig(builder, photoTargetsOffset, playerPerformOffset, cameraParamsOffset, _o.NullMask);
	}
}
