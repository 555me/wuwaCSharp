using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class NetTestData : IMessage<NetTestData>, IMessage, IEquatable<NetTestData>, IDeepCloneable<NetTestData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int DataDoubleFieldNumber = 1;

	private double dataDouble_;

	public const int DataFloatFieldNumber = 2;

	private float dataFloat_;

	public const int DataInt32FieldNumber = 3;

	private int dataInt32_;

	public const int DataSInt32FieldNumber = 4;

	private int dataSInt32_;

	public const int DataUInt32FieldNumber = 5;

	private uint dataUInt32_;

	public const int DataInt64FieldNumber = 6;

	private long dataInt64_;

	public const int DataSInt64FieldNumber = 7;

	private long dataSInt64_;

	public const int DataUInt64FieldNumber = 8;

	private ulong dataUInt64_;

	public const int DataFixed32FieldNumber = 9;

	private uint dataFixed32_;

	public const int DataFixed64FieldNumber = 10;

	private ulong dataFixed64_;

	public const int DataSFixed32FieldNumber = 11;

	private int dataSFixed32_;

	public const int DataSFixed64FieldNumber = 12;

	private long dataSFixed64_;

	public const int DataBoolFieldNumber = 13;

	private bool dataBool_;

	public const int DataStringFieldNumber = 14;

	private string dataString_ = "";

	public const int DataBytesFieldNumber = 15;

	private ByteString dataBytes_ = ByteString.Empty;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public double DataDouble
	{
		get
		{
			return dataDouble_;
		}
		set
		{
			dataDouble_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public float DataFloat
	{
		get
		{
			return dataFloat_;
		}
		set
		{
			dataFloat_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DataInt32
	{
		get
		{
			return dataInt32_;
		}
		set
		{
			dataInt32_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DataSInt32
	{
		get
		{
			return dataSInt32_;
		}
		set
		{
			dataSInt32_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DataUInt32
	{
		get
		{
			return dataUInt32_;
		}
		set
		{
			dataUInt32_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long DataInt64
	{
		get
		{
			return dataInt64_;
		}
		set
		{
			dataInt64_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long DataSInt64
	{
		get
		{
			return dataSInt64_;
		}
		set
		{
			dataSInt64_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong DataUInt64
	{
		get
		{
			return dataUInt64_;
		}
		set
		{
			dataUInt64_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DataFixed32
	{
		get
		{
			return dataFixed32_;
		}
		set
		{
			dataFixed32_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong DataFixed64
	{
		get
		{
			return dataFixed64_;
		}
		set
		{
			dataFixed64_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int DataSFixed32
	{
		get
		{
			return dataSFixed32_;
		}
		set
		{
			dataSFixed32_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long DataSFixed64
	{
		get
		{
			return dataSFixed64_;
		}
		set
		{
			dataSFixed64_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool DataBool
	{
		get
		{
			return dataBool_;
		}
		set
		{
			dataBool_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string DataString
	{
		get
		{
			return dataString_;
		}
		set
		{
			dataString_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ByteString DataBytes
	{
		get
		{
			return dataBytes_;
		}
		set
		{
			dataBytes_ = ProtoPreconditions.CheckNotNull<ByteString>(value, "value");
		}
	}

	public static NetTestData Create()
	{
		return new NetTestData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NetTestData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NetTestData(NetTestData other)
		: this()
	{
		dataDouble_ = other.dataDouble_;
		dataFloat_ = other.dataFloat_;
		dataInt32_ = other.dataInt32_;
		dataSInt32_ = other.dataSInt32_;
		dataUInt32_ = other.dataUInt32_;
		dataInt64_ = other.dataInt64_;
		dataSInt64_ = other.dataSInt64_;
		dataUInt64_ = other.dataUInt64_;
		dataFixed32_ = other.dataFixed32_;
		dataFixed64_ = other.dataFixed64_;
		dataSFixed32_ = other.dataSFixed32_;
		dataSFixed64_ = other.dataSFixed64_;
		dataBool_ = other.dataBool_;
		dataString_ = other.dataString_;
		dataBytes_ = other.dataBytes_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NetTestData Clone()
	{
		return new NetTestData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as NetTestData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NetTestData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.Equals(DataDouble, other.DataDouble))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(DataFloat, other.DataFloat))
		{
			return false;
		}
		if (DataInt32 != other.DataInt32)
		{
			return false;
		}
		if (DataSInt32 != other.DataSInt32)
		{
			return false;
		}
		if (DataUInt32 != other.DataUInt32)
		{
			return false;
		}
		if (DataInt64 != other.DataInt64)
		{
			return false;
		}
		if (DataSInt64 != other.DataSInt64)
		{
			return false;
		}
		if (DataUInt64 != other.DataUInt64)
		{
			return false;
		}
		if (DataFixed32 != other.DataFixed32)
		{
			return false;
		}
		if (DataFixed64 != other.DataFixed64)
		{
			return false;
		}
		if (DataSFixed32 != other.DataSFixed32)
		{
			return false;
		}
		if (DataSFixed64 != other.DataSFixed64)
		{
			return false;
		}
		if (DataBool != other.DataBool)
		{
			return false;
		}
		if (DataString != other.DataString)
		{
			return false;
		}
		if (DataBytes != other.DataBytes)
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
		if (DataDouble != 0.0)
		{
			num ^= ProtobufEqualityComparers.BitwiseDoubleEqualityComparer.GetHashCode(DataDouble);
		}
		if (DataFloat != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(DataFloat);
		}
		if (DataInt32 != 0)
		{
			num ^= DataInt32.GetHashCode();
		}
		if (DataSInt32 != 0)
		{
			num ^= DataSInt32.GetHashCode();
		}
		if (DataUInt32 != 0)
		{
			num ^= DataUInt32.GetHashCode();
		}
		if (DataInt64 != 0L)
		{
			num ^= DataInt64.GetHashCode();
		}
		if (DataSInt64 != 0L)
		{
			num ^= DataSInt64.GetHashCode();
		}
		if (DataUInt64 != 0L)
		{
			num ^= DataUInt64.GetHashCode();
		}
		if (DataFixed32 != 0)
		{
			num ^= DataFixed32.GetHashCode();
		}
		if (DataFixed64 != 0L)
		{
			num ^= DataFixed64.GetHashCode();
		}
		if (DataSFixed32 != 0)
		{
			num ^= DataSFixed32.GetHashCode();
		}
		if (DataSFixed64 != 0L)
		{
			num ^= DataSFixed64.GetHashCode();
		}
		if (DataBool)
		{
			num ^= DataBool.GetHashCode();
		}
		if (DataString.Length != 0)
		{
			num ^= DataString.GetHashCode();
		}
		if (DataBytes.Length != 0)
		{
			num ^= ((object)DataBytes).GetHashCode();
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
		if (DataDouble != 0.0)
		{
			output.WriteRawTag((byte)9);
			output.WriteDouble(DataDouble);
		}
		if (DataFloat != 0f)
		{
			output.WriteRawTag((byte)21);
			output.WriteFloat(DataFloat);
		}
		if (DataInt32 != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(DataInt32);
		}
		if (DataSInt32 != 0)
		{
			output.WriteRawTag((byte)32);
			output.WriteSInt32(DataSInt32);
		}
		if (DataUInt32 != 0)
		{
			output.WriteRawTag((byte)40);
			output.WriteUInt32(DataUInt32);
		}
		if (DataInt64 != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(DataInt64);
		}
		if (DataSInt64 != 0L)
		{
			output.WriteRawTag((byte)56);
			output.WriteSInt64(DataSInt64);
		}
		if (DataUInt64 != 0L)
		{
			output.WriteRawTag((byte)64);
			output.WriteUInt64(DataUInt64);
		}
		if (DataFixed32 != 0)
		{
			output.WriteRawTag((byte)77);
			output.WriteFixed32(DataFixed32);
		}
		if (DataFixed64 != 0L)
		{
			output.WriteRawTag((byte)81);
			output.WriteFixed64(DataFixed64);
		}
		if (DataSFixed32 != 0)
		{
			output.WriteRawTag((byte)93);
			output.WriteSFixed32(DataSFixed32);
		}
		if (DataSFixed64 != 0L)
		{
			output.WriteRawTag((byte)97);
			output.WriteSFixed64(DataSFixed64);
		}
		if (DataBool)
		{
			output.WriteRawTag((byte)104);
			output.WriteBool(DataBool);
		}
		if (DataString.Length != 0)
		{
			output.WriteRawTag((byte)114);
			output.WriteString(DataString);
		}
		if (DataBytes.Length != 0)
		{
			output.WriteRawTag((byte)122);
			output.WriteBytes(DataBytes);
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
		if (DataDouble != 0.0)
		{
			num += 9;
		}
		if (DataFloat != 0f)
		{
			num += 5;
		}
		if (DataInt32 != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(DataInt32);
		}
		if (DataSInt32 != 0)
		{
			num += 1 + CodedOutputStream.ComputeSInt32Size(DataSInt32);
		}
		if (DataUInt32 != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DataUInt32);
		}
		if (DataInt64 != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(DataInt64);
		}
		if (DataSInt64 != 0L)
		{
			num += 1 + CodedOutputStream.ComputeSInt64Size(DataSInt64);
		}
		if (DataUInt64 != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(DataUInt64);
		}
		if (DataFixed32 != 0)
		{
			num += 5;
		}
		if (DataFixed64 != 0L)
		{
			num += 9;
		}
		if (DataSFixed32 != 0)
		{
			num += 5;
		}
		if (DataSFixed64 != 0L)
		{
			num += 9;
		}
		if (DataBool)
		{
			num += 2;
		}
		if (DataString.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(DataString);
		}
		if (DataBytes.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(DataBytes);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NetTestData other)
	{
		if (other != null)
		{
			if (other.DataDouble != 0.0)
			{
				DataDouble = other.DataDouble;
			}
			if (other.DataFloat != 0f)
			{
				DataFloat = other.DataFloat;
			}
			if (other.DataInt32 != 0)
			{
				DataInt32 = other.DataInt32;
			}
			if (other.DataSInt32 != 0)
			{
				DataSInt32 = other.DataSInt32;
			}
			if (other.DataUInt32 != 0)
			{
				DataUInt32 = other.DataUInt32;
			}
			if (other.DataInt64 != 0L)
			{
				DataInt64 = other.DataInt64;
			}
			if (other.DataSInt64 != 0L)
			{
				DataSInt64 = other.DataSInt64;
			}
			if (other.DataUInt64 != 0L)
			{
				DataUInt64 = other.DataUInt64;
			}
			if (other.DataFixed32 != 0)
			{
				DataFixed32 = other.DataFixed32;
			}
			if (other.DataFixed64 != 0L)
			{
				DataFixed64 = other.DataFixed64;
			}
			if (other.DataSFixed32 != 0)
			{
				DataSFixed32 = other.DataSFixed32;
			}
			if (other.DataSFixed64 != 0L)
			{
				DataSFixed64 = other.DataSFixed64;
			}
			if (other.DataBool)
			{
				DataBool = other.DataBool;
			}
			if (other.DataString.Length != 0)
			{
				DataString = other.DataString;
			}
			if (other.DataBytes.Length != 0)
			{
				DataBytes = other.DataBytes;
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
			case 9u:
				DataDouble = input.ReadDouble();
				break;
			case 21u:
				DataFloat = input.ReadFloat();
				break;
			case 24u:
				DataInt32 = input.ReadInt32();
				break;
			case 32u:
				DataSInt32 = input.ReadSInt32();
				break;
			case 40u:
				DataUInt32 = input.ReadUInt32();
				break;
			case 48u:
				DataInt64 = input.ReadInt64();
				break;
			case 56u:
				DataSInt64 = input.ReadSInt64();
				break;
			case 64u:
				DataUInt64 = input.ReadUInt64();
				break;
			case 77u:
				DataFixed32 = input.ReadFixed32();
				break;
			case 81u:
				DataFixed64 = input.ReadFixed64();
				break;
			case 93u:
				DataSFixed32 = input.ReadSFixed32();
				break;
			case 97u:
				DataSFixed64 = input.ReadSFixed64();
				break;
			case 104u:
				DataBool = input.ReadBool();
				break;
			case 114u:
				DataString = input.ReadString();
				break;
			case 122u:
				DataBytes = input.ReadBytes();
				break;
			}
		}
	}
}
