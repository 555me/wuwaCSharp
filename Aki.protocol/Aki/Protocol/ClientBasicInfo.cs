using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ClientBasicInfo : IMessage<ClientBasicInfo>, IMessage, IEquatable<ClientBasicInfo>, IDeepCloneable<ClientBasicInfo>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PlatformFieldNumber = 1;

	private string platform_ = "";

	public const int DeviceIdFieldNumber = 2;

	private string deviceId_ = "";

	public const int NetStatusFieldNumber = 3;

	private NetStatusType netStatus_;

	public const int ModelFieldNumber = 4;

	private string model_ = "";

	public const int CPUFieldNumber = 5;

	private string cPU_ = "";

	public const int DeviceLevelFieldNumber = 6;

	private ClientDeviceLevel deviceLevel_;

	public const int LanguageFieldNumber = 7;

	private int language_;

	public const int DistinctIdFieldNumber = 8;

	private string distinctId_ = "";

	public const int MacAddressFieldNumber = 9;

	private string macAddress_ = "";

	public const int PkgIdFieldNumber = 10;

	private string pkgId_ = "";

	public const int ServerTagFieldNumber = 11;

	private string serverTag_ = "";

	public const int SystemLanguageFieldNumber = 12;

	private string systemLanguage_ = "";

	public const int OSFieldNumber = 13;

	private string oS_ = "";

	public const int DeviceId2ShuShuFieldNumber = 14;

	private string deviceId2ShuShu_ = "";

	public const int ScreenHeightFieldNumber = 15;

	private int screenHeight_;

	public const int ScreenWidthFieldNumber = 16;

	private int screenWidth_;

	public const int DeviceInfoFieldNumber = 17;

	private string deviceInfo_ = "";

	public const int DriverDateFieldNumber = 18;

	private string driverDate_ = "";

	public const int ClientVersionFieldNumber = 19;

	private string clientVersion_ = "";

	public const int OSVersionFieldNumber = 20;

	private string oSVersion_ = "";

	public const int QualityVersionFieldNumber = 21;

	private int qualityVersion_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Platform
	{
		get
		{
			return platform_;
		}
		set
		{
			platform_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string DeviceId
	{
		get
		{
			return deviceId_;
		}
		set
		{
			deviceId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NetStatusType NetStatus
	{
		get
		{
			return netStatus_;
		}
		set
		{
			netStatus_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string Model
	{
		get
		{
			return model_;
		}
		set
		{
			model_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string CPU
	{
		get
		{
			return cPU_;
		}
		set
		{
			cPU_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientDeviceLevel DeviceLevel
	{
		get
		{
			return deviceLevel_;
		}
		set
		{
			deviceLevel_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int Language
	{
		get
		{
			return language_;
		}
		set
		{
			language_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string DistinctId
	{
		get
		{
			return distinctId_;
		}
		set
		{
			distinctId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string MacAddress
	{
		get
		{
			return macAddress_;
		}
		set
		{
			macAddress_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string PkgId
	{
		get
		{
			return pkgId_;
		}
		set
		{
			pkgId_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ServerTag
	{
		get
		{
			return serverTag_;
		}
		set
		{
			serverTag_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string SystemLanguage
	{
		get
		{
			return systemLanguage_;
		}
		set
		{
			systemLanguage_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string OS
	{
		get
		{
			return oS_;
		}
		set
		{
			oS_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string DeviceId2ShuShu
	{
		get
		{
			return deviceId2ShuShu_;
		}
		set
		{
			deviceId2ShuShu_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ScreenHeight
	{
		get
		{
			return screenHeight_;
		}
		set
		{
			screenHeight_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int ScreenWidth
	{
		get
		{
			return screenWidth_;
		}
		set
		{
			screenWidth_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string DeviceInfo
	{
		get
		{
			return deviceInfo_;
		}
		set
		{
			deviceInfo_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string DriverDate
	{
		get
		{
			return driverDate_;
		}
		set
		{
			driverDate_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ClientVersion
	{
		get
		{
			return clientVersion_;
		}
		set
		{
			clientVersion_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string OSVersion
	{
		get
		{
			return oSVersion_;
		}
		set
		{
			oSVersion_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int QualityVersion
	{
		get
		{
			return qualityVersion_;
		}
		set
		{
			qualityVersion_ = value;
		}
	}

	public static ClientBasicInfo Create()
	{
		return new ClientBasicInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientBasicInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientBasicInfo(ClientBasicInfo other)
		: this()
	{
		platform_ = other.platform_;
		deviceId_ = other.deviceId_;
		netStatus_ = other.netStatus_;
		model_ = other.model_;
		cPU_ = other.cPU_;
		deviceLevel_ = other.deviceLevel_;
		language_ = other.language_;
		distinctId_ = other.distinctId_;
		macAddress_ = other.macAddress_;
		pkgId_ = other.pkgId_;
		serverTag_ = other.serverTag_;
		systemLanguage_ = other.systemLanguage_;
		oS_ = other.oS_;
		deviceId2ShuShu_ = other.deviceId2ShuShu_;
		screenHeight_ = other.screenHeight_;
		screenWidth_ = other.screenWidth_;
		deviceInfo_ = other.deviceInfo_;
		driverDate_ = other.driverDate_;
		clientVersion_ = other.clientVersion_;
		oSVersion_ = other.oSVersion_;
		qualityVersion_ = other.qualityVersion_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ClientBasicInfo Clone()
	{
		return new ClientBasicInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ClientBasicInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ClientBasicInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Platform != other.Platform)
		{
			return false;
		}
		if (DeviceId != other.DeviceId)
		{
			return false;
		}
		if (NetStatus != other.NetStatus)
		{
			return false;
		}
		if (Model != other.Model)
		{
			return false;
		}
		if (CPU != other.CPU)
		{
			return false;
		}
		if (DeviceLevel != other.DeviceLevel)
		{
			return false;
		}
		if (Language != other.Language)
		{
			return false;
		}
		if (DistinctId != other.DistinctId)
		{
			return false;
		}
		if (MacAddress != other.MacAddress)
		{
			return false;
		}
		if (PkgId != other.PkgId)
		{
			return false;
		}
		if (ServerTag != other.ServerTag)
		{
			return false;
		}
		if (SystemLanguage != other.SystemLanguage)
		{
			return false;
		}
		if (OS != other.OS)
		{
			return false;
		}
		if (DeviceId2ShuShu != other.DeviceId2ShuShu)
		{
			return false;
		}
		if (ScreenHeight != other.ScreenHeight)
		{
			return false;
		}
		if (ScreenWidth != other.ScreenWidth)
		{
			return false;
		}
		if (DeviceInfo != other.DeviceInfo)
		{
			return false;
		}
		if (DriverDate != other.DriverDate)
		{
			return false;
		}
		if (ClientVersion != other.ClientVersion)
		{
			return false;
		}
		if (OSVersion != other.OSVersion)
		{
			return false;
		}
		if (QualityVersion != other.QualityVersion)
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (Platform.Length != 0)
		{
			num ^= Platform.GetHashCode();
		}
		if (DeviceId.Length != 0)
		{
			num ^= DeviceId.GetHashCode();
		}
		if (NetStatus != NetStatusType.Wifi)
		{
			num ^= NetStatus.GetHashCode();
		}
		if (Model.Length != 0)
		{
			num ^= Model.GetHashCode();
		}
		if (CPU.Length != 0)
		{
			num ^= CPU.GetHashCode();
		}
		if (DeviceLevel != ClientDeviceLevel.Low)
		{
			num ^= DeviceLevel.GetHashCode();
		}
		if (Language != 0)
		{
			num ^= Language.GetHashCode();
		}
		if (DistinctId.Length != 0)
		{
			num ^= DistinctId.GetHashCode();
		}
		if (MacAddress.Length != 0)
		{
			num ^= MacAddress.GetHashCode();
		}
		if (PkgId.Length != 0)
		{
			num ^= PkgId.GetHashCode();
		}
		if (ServerTag.Length != 0)
		{
			num ^= ServerTag.GetHashCode();
		}
		if (SystemLanguage.Length != 0)
		{
			num ^= SystemLanguage.GetHashCode();
		}
		if (OS.Length != 0)
		{
			num ^= OS.GetHashCode();
		}
		if (DeviceId2ShuShu.Length != 0)
		{
			num ^= DeviceId2ShuShu.GetHashCode();
		}
		if (ScreenHeight != 0)
		{
			num ^= ScreenHeight.GetHashCode();
		}
		if (ScreenWidth != 0)
		{
			num ^= ScreenWidth.GetHashCode();
		}
		if (DeviceInfo.Length != 0)
		{
			num ^= DeviceInfo.GetHashCode();
		}
		if (DriverDate.Length != 0)
		{
			num ^= DriverDate.GetHashCode();
		}
		if (ClientVersion.Length != 0)
		{
			num ^= ClientVersion.GetHashCode();
		}
		if (OSVersion.Length != 0)
		{
			num ^= OSVersion.GetHashCode();
		}
		if (QualityVersion != 0)
		{
			num ^= QualityVersion.GetHashCode();
		}
		if (_unknownFields != null)
		{
			num ^= ((object)_unknownFields).GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return GetType().Name;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (Platform.Length != 0)
		{
			output.WriteRawTag((byte)10);
			output.WriteString(Platform);
		}
		if (DeviceId.Length != 0)
		{
			output.WriteRawTag((byte)18);
			output.WriteString(DeviceId);
		}
		if (NetStatus != NetStatusType.Wifi)
		{
			output.WriteRawTag((byte)24);
			output.WriteEnum((int)NetStatus);
		}
		if (Model.Length != 0)
		{
			output.WriteRawTag((byte)34);
			output.WriteString(Model);
		}
		if (CPU.Length != 0)
		{
			output.WriteRawTag((byte)42);
			output.WriteString(CPU);
		}
		if (DeviceLevel != ClientDeviceLevel.Low)
		{
			output.WriteRawTag((byte)48);
			output.WriteEnum((int)DeviceLevel);
		}
		if (Language != 0)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt32(Language);
		}
		if (DistinctId.Length != 0)
		{
			output.WriteRawTag((byte)66);
			output.WriteString(DistinctId);
		}
		if (MacAddress.Length != 0)
		{
			output.WriteRawTag((byte)74);
			output.WriteString(MacAddress);
		}
		if (PkgId.Length != 0)
		{
			output.WriteRawTag((byte)82);
			output.WriteString(PkgId);
		}
		if (ServerTag.Length != 0)
		{
			output.WriteRawTag((byte)90);
			output.WriteString(ServerTag);
		}
		if (SystemLanguage.Length != 0)
		{
			output.WriteRawTag((byte)98);
			output.WriteString(SystemLanguage);
		}
		if (OS.Length != 0)
		{
			output.WriteRawTag((byte)106);
			output.WriteString(OS);
		}
		if (DeviceId2ShuShu.Length != 0)
		{
			output.WriteRawTag((byte)114);
			output.WriteString(DeviceId2ShuShu);
		}
		if (ScreenHeight != 0)
		{
			output.WriteRawTag((byte)120);
			output.WriteInt32(ScreenHeight);
		}
		if (ScreenWidth != 0)
		{
			output.WriteRawTag((byte)128, (byte)1);
			output.WriteInt32(ScreenWidth);
		}
		if (DeviceInfo.Length != 0)
		{
			output.WriteRawTag((byte)138, (byte)1);
			output.WriteString(DeviceInfo);
		}
		if (DriverDate.Length != 0)
		{
			output.WriteRawTag((byte)146, (byte)1);
			output.WriteString(DriverDate);
		}
		if (ClientVersion.Length != 0)
		{
			output.WriteRawTag((byte)154, (byte)1);
			output.WriteString(ClientVersion);
		}
		if (OSVersion.Length != 0)
		{
			output.WriteRawTag((byte)162, (byte)1);
			output.WriteString(OSVersion);
		}
		if (QualityVersion != 0)
		{
			output.WriteRawTag((byte)168, (byte)1);
			output.WriteInt32(QualityVersion);
		}
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (Platform.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Platform);
		}
		if (DeviceId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DeviceId);
		}
		if (NetStatus != NetStatusType.Wifi)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NetStatus);
		}
		if (Model.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(Model);
		}
		if (CPU.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(CPU);
		}
		if (DeviceLevel != ClientDeviceLevel.Low)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)DeviceLevel);
		}
		if (Language != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Language);
		}
		if (DistinctId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DistinctId);
		}
		if (MacAddress.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MacAddress);
		}
		if (PkgId.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PkgId);
		}
		if (ServerTag.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ServerTag);
		}
		if (SystemLanguage.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(SystemLanguage);
		}
		if (OS.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(OS);
		}
		if (DeviceId2ShuShu.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DeviceId2ShuShu);
		}
		if (ScreenHeight != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ScreenHeight);
		}
		if (ScreenWidth != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(ScreenWidth);
		}
		if (DeviceInfo.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DeviceInfo);
		}
		if (DriverDate.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(DriverDate);
		}
		if (ClientVersion.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(ClientVersion);
		}
		if (OSVersion.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(OSVersion);
		}
		if (QualityVersion != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(QualityVersion);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ClientBasicInfo other)
	{
		if (other != null)
		{
			if (other.Platform.Length != 0)
			{
				Platform = other.Platform;
			}
			if (other.DeviceId.Length != 0)
			{
				DeviceId = other.DeviceId;
			}
			if (other.NetStatus != NetStatusType.Wifi)
			{
				NetStatus = other.NetStatus;
			}
			if (other.Model.Length != 0)
			{
				Model = other.Model;
			}
			if (other.CPU.Length != 0)
			{
				CPU = other.CPU;
			}
			if (other.DeviceLevel != ClientDeviceLevel.Low)
			{
				DeviceLevel = other.DeviceLevel;
			}
			if (other.Language != 0)
			{
				Language = other.Language;
			}
			if (other.DistinctId.Length != 0)
			{
				DistinctId = other.DistinctId;
			}
			if (other.MacAddress.Length != 0)
			{
				MacAddress = other.MacAddress;
			}
			if (other.PkgId.Length != 0)
			{
				PkgId = other.PkgId;
			}
			if (other.ServerTag.Length != 0)
			{
				ServerTag = other.ServerTag;
			}
			if (other.SystemLanguage.Length != 0)
			{
				SystemLanguage = other.SystemLanguage;
			}
			if (other.OS.Length != 0)
			{
				OS = other.OS;
			}
			if (other.DeviceId2ShuShu.Length != 0)
			{
				DeviceId2ShuShu = other.DeviceId2ShuShu;
			}
			if (other.ScreenHeight != 0)
			{
				ScreenHeight = other.ScreenHeight;
			}
			if (other.ScreenWidth != 0)
			{
				ScreenWidth = other.ScreenWidth;
			}
			if (other.DeviceInfo.Length != 0)
			{
				DeviceInfo = other.DeviceInfo;
			}
			if (other.DriverDate.Length != 0)
			{
				DriverDate = other.DriverDate;
			}
			if (other.ClientVersion.Length != 0)
			{
				ClientVersion = other.ClientVersion;
			}
			if (other.OSVersion.Length != 0)
			{
				OSVersion = other.OSVersion;
			}
			if (other.QualityVersion != 0)
			{
				QualityVersion = other.QualityVersion;
			}
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage((IMessage)(object)this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0 && (num & 7) != 4)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 10u:
				Platform = input.ReadString();
				break;
			case 18u:
				DeviceId = input.ReadString();
				break;
			case 24u:
				NetStatus = (NetStatusType)input.ReadEnum();
				break;
			case 34u:
				Model = input.ReadString();
				break;
			case 42u:
				CPU = input.ReadString();
				break;
			case 48u:
				DeviceLevel = (ClientDeviceLevel)input.ReadEnum();
				break;
			case 56u:
				Language = input.ReadInt32();
				break;
			case 66u:
				DistinctId = input.ReadString();
				break;
			case 74u:
				MacAddress = input.ReadString();
				break;
			case 82u:
				PkgId = input.ReadString();
				break;
			case 90u:
				ServerTag = input.ReadString();
				break;
			case 98u:
				SystemLanguage = input.ReadString();
				break;
			case 106u:
				OS = input.ReadString();
				break;
			case 114u:
				DeviceId2ShuShu = input.ReadString();
				break;
			case 120u:
				ScreenHeight = input.ReadInt32();
				break;
			case 128u:
				ScreenWidth = input.ReadInt32();
				break;
			case 138u:
				DeviceInfo = input.ReadString();
				break;
			case 146u:
				DriverDate = input.ReadString();
				break;
			case 154u:
				ClientVersion = input.ReadString();
				break;
			case 162u:
				OSVersion = input.ReadString();
				break;
			case 168u:
				QualityVersion = input.ReadInt32();
				break;
			}
		}
	}
}
