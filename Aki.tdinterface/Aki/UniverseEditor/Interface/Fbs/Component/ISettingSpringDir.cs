using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISettingSpringDir : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsSettingDir
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsRotator
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IVectorInfo? SpringDir
	{
		get
		{
			int num = __p.__offset(8);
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

	public static ISettingSpringDir GetRootAsISettingSpringDir(ByteBuffer _bb)
	{
		return GetRootAsISettingSpringDir(_bb, default);
	}

	public static ISettingSpringDir GetRootAsISettingSpringDir(ByteBuffer _bb, ISettingSpringDir obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISettingSpringDir __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISettingSpringDir> CreateISettingSpringDir(FlatBufferBuilder builder, bool IsSettingDir = false, bool IsRotator = false, Offset<IVectorInfo> SpringDirOffset = default(Offset<IVectorInfo>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddSpringDir(builder, SpringDirOffset);
		AddIsRotator(builder, IsRotator);
		AddIsSettingDir(builder, IsSettingDir);
		return EndISettingSpringDir(builder);
	}

	public static void StartISettingSpringDir(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddIsSettingDir(FlatBufferBuilder builder, bool isSettingDir)
	{
		builder.AddBool(0, isSettingDir, false);
	}

	public static void AddIsRotator(FlatBufferBuilder builder, bool isRotator)
	{
		builder.AddBool(1, isRotator, false);
	}

	public static void AddSpringDir(FlatBufferBuilder builder, Offset<IVectorInfo> springDirOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, springDirOffset.Value, 0);
	}

	public static Offset<ISettingSpringDir> EndISettingSpringDir(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISettingSpringDir>(builder.EndTable());
	}

	public ISettingSpringDirT UnPack()
	{
		ISettingSpringDirT settingSpringDirT = new ISettingSpringDirT();
		UnPackTo(settingSpringDirT);
		return settingSpringDirT;
	}

	public void UnPackTo(ISettingSpringDirT _o)
	{
		_o.IsSettingDir = IsSettingDir;
		_o.IsRotator = IsRotator;
		_o.SpringDir = (SpringDir.HasValue ? SpringDir.Value.UnPack() : null);
	}

	public static Offset<ISettingSpringDir> Pack(FlatBufferBuilder builder, ISettingSpringDirT _o)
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
		Offset<IVectorInfo> springDirOffset = ((_o.SpringDir == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.SpringDir));
		return CreateISettingSpringDir(builder, _o.IsSettingDir, _o.IsRotator, springDirOffset);
	}
}
