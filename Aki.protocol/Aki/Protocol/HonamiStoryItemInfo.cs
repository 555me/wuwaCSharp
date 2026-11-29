using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class HonamiStoryItemInfo : IMessage<HonamiStoryItemInfo>, IMessage, IEquatable<HonamiStoryItemInfo>, IDeepCloneable<HonamiStoryItemInfo>, IBufferMessage
{
	public enum HonamiStoryItemInfoContextOneofCase
	{
		None = 0,
		HonamiStoryNormalItemInfo = 4,
		HonamiStoryEquipItemInfo = 5
	}

	private UnknownFieldSet _unknownFields;

	public const int IncrIdFieldNumber = 1;

	private int incrId_;

	public const int HonamiStoryItemIdFieldNumber = 2;

	private int honamiStoryItemId_;

	public const int FuncValueFieldNumber = 3;

	private int funcValue_;

	public const int HonamiStoryNormalItemInfoFieldNumber = 4;

	public const int HonamiStoryEquipItemInfoFieldNumber = 5;

	private object honamiStoryItemInfoContext_;

	private HonamiStoryItemInfoContextOneofCase honamiStoryItemInfoContextCase_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int IncrId
	{
		get
		{
			return incrId_;
		}
		set
		{
			incrId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int HonamiStoryItemId
	{
		get
		{
			return honamiStoryItemId_;
		}
		set
		{
			honamiStoryItemId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int FuncValue
	{
		get
		{
			return funcValue_;
		}
		set
		{
			funcValue_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryNormalItemInfo HonamiStoryNormalItemInfo
	{
		get
		{
			if (honamiStoryItemInfoContextCase_ != HonamiStoryItemInfoContextOneofCase.HonamiStoryNormalItemInfo)
			{
				return null;
			}
			return (HonamiStoryNormalItemInfo)honamiStoryItemInfoContext_;
		}
		set
		{
			honamiStoryItemInfoContext_ = value;
			honamiStoryItemInfoContextCase_ = ((value != null) ? HonamiStoryItemInfoContextOneofCase.HonamiStoryNormalItemInfo : HonamiStoryItemInfoContextOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryEquipItemInfo HonamiStoryEquipItemInfo
	{
		get
		{
			if (honamiStoryItemInfoContextCase_ != HonamiStoryItemInfoContextOneofCase.HonamiStoryEquipItemInfo)
			{
				return null;
			}
			return (HonamiStoryEquipItemInfo)honamiStoryItemInfoContext_;
		}
		set
		{
			honamiStoryItemInfoContext_ = value;
			honamiStoryItemInfoContextCase_ = ((value != null) ? HonamiStoryItemInfoContextOneofCase.HonamiStoryEquipItemInfo : HonamiStoryItemInfoContextOneofCase.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryItemInfoContextOneofCase HonamiStoryItemInfoContextCase => honamiStoryItemInfoContextCase_;

	public static HonamiStoryItemInfo Create()
	{
		return new HonamiStoryItemInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryItemInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryItemInfo(HonamiStoryItemInfo other)
		: this()
	{
		incrId_ = other.incrId_;
		honamiStoryItemId_ = other.honamiStoryItemId_;
		funcValue_ = other.funcValue_;
		switch (other.HonamiStoryItemInfoContextCase)
		{
		case HonamiStoryItemInfoContextOneofCase.HonamiStoryNormalItemInfo:
			HonamiStoryNormalItemInfo = other.HonamiStoryNormalItemInfo.Clone();
			break;
		case HonamiStoryItemInfoContextOneofCase.HonamiStoryEquipItemInfo:
			HonamiStoryEquipItemInfo = other.HonamiStoryEquipItemInfo.Clone();
			break;
		}
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HonamiStoryItemInfo Clone()
	{
		return new HonamiStoryItemInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void ClearHonamiStoryItemInfoContext()
	{
		honamiStoryItemInfoContextCase_ = HonamiStoryItemInfoContextOneofCase.None;
		honamiStoryItemInfoContext_ = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as HonamiStoryItemInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HonamiStoryItemInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (IncrId != other.IncrId)
		{
			return false;
		}
		if (HonamiStoryItemId != other.HonamiStoryItemId)
		{
			return false;
		}
		if (FuncValue != other.FuncValue)
		{
			return false;
		}
		if (!object.Equals(HonamiStoryNormalItemInfo, other.HonamiStoryNormalItemInfo))
		{
			return false;
		}
		if (!object.Equals(HonamiStoryEquipItemInfo, other.HonamiStoryEquipItemInfo))
		{
			return false;
		}
		if (HonamiStoryItemInfoContextCase != other.HonamiStoryItemInfoContextCase)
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
		if (IncrId != 0)
		{
			num ^= IncrId.GetHashCode();
		}
		if (HonamiStoryItemId != 0)
		{
			num ^= HonamiStoryItemId.GetHashCode();
		}
		if (FuncValue != 0)
		{
			num ^= FuncValue.GetHashCode();
		}
		if (honamiStoryItemInfoContextCase_ == HonamiStoryItemInfoContextOneofCase.HonamiStoryNormalItemInfo)
		{
			num ^= HonamiStoryNormalItemInfo.GetHashCode();
		}
		if (honamiStoryItemInfoContextCase_ == HonamiStoryItemInfoContextOneofCase.HonamiStoryEquipItemInfo)
		{
			num ^= HonamiStoryEquipItemInfo.GetHashCode();
		}
		num ^= (int)honamiStoryItemInfoContextCase_;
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
		if (IncrId != 0)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt32(IncrId);
		}
		if (HonamiStoryItemId != 0)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt32(HonamiStoryItemId);
		}
		if (FuncValue != 0)
		{
			output.WriteRawTag((byte)24);
			output.WriteInt32(FuncValue);
		}
		if (honamiStoryItemInfoContextCase_ == HonamiStoryItemInfoContextOneofCase.HonamiStoryNormalItemInfo)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)HonamiStoryNormalItemInfo);
		}
		if (honamiStoryItemInfoContextCase_ == HonamiStoryItemInfoContextOneofCase.HonamiStoryEquipItemInfo)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)HonamiStoryEquipItemInfo);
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
		if (IncrId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(IncrId);
		}
		if (HonamiStoryItemId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(HonamiStoryItemId);
		}
		if (FuncValue != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(FuncValue);
		}
		if (honamiStoryItemInfoContextCase_ == HonamiStoryItemInfoContextOneofCase.HonamiStoryNormalItemInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HonamiStoryNormalItemInfo);
		}
		if (honamiStoryItemInfoContextCase_ == HonamiStoryItemInfoContextOneofCase.HonamiStoryEquipItemInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)HonamiStoryEquipItemInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HonamiStoryItemInfo other)
	{
		if (other == null)
		{
			return;
		}
		if (other.IncrId != 0)
		{
			IncrId = other.IncrId;
		}
		if (other.HonamiStoryItemId != 0)
		{
			HonamiStoryItemId = other.HonamiStoryItemId;
		}
		if (other.FuncValue != 0)
		{
			FuncValue = other.FuncValue;
		}
		switch (other.HonamiStoryItemInfoContextCase)
		{
		case HonamiStoryItemInfoContextOneofCase.HonamiStoryNormalItemInfo:
			if (HonamiStoryNormalItemInfo == null)
			{
				HonamiStoryNormalItemInfo = new HonamiStoryNormalItemInfo();
			}
			HonamiStoryNormalItemInfo.MergeFrom(other.HonamiStoryNormalItemInfo);
			break;
		case HonamiStoryItemInfoContextOneofCase.HonamiStoryEquipItemInfo:
			if (HonamiStoryEquipItemInfo == null)
			{
				HonamiStoryEquipItemInfo = new HonamiStoryEquipItemInfo();
			}
			HonamiStoryEquipItemInfo.MergeFrom(other.HonamiStoryEquipItemInfo);
			break;
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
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
			case 8u:
				IncrId = input.ReadInt32();
				break;
			case 16u:
				HonamiStoryItemId = input.ReadInt32();
				break;
			case 24u:
				FuncValue = input.ReadInt32();
				break;
			case 34u:
			{
				HonamiStoryNormalItemInfo honamiStoryNormalItemInfo = new HonamiStoryNormalItemInfo();
				if (honamiStoryItemInfoContextCase_ == HonamiStoryItemInfoContextOneofCase.HonamiStoryNormalItemInfo)
				{
					honamiStoryNormalItemInfo.MergeFrom(HonamiStoryNormalItemInfo);
				}
				input.ReadMessage((IMessage)(object)honamiStoryNormalItemInfo);
				HonamiStoryNormalItemInfo = honamiStoryNormalItemInfo;
				break;
			}
			case 42u:
			{
				HonamiStoryEquipItemInfo honamiStoryEquipItemInfo = new HonamiStoryEquipItemInfo();
				if (honamiStoryItemInfoContextCase_ == HonamiStoryItemInfoContextOneofCase.HonamiStoryEquipItemInfo)
				{
					honamiStoryEquipItemInfo.MergeFrom(HonamiStoryEquipItemInfo);
				}
				input.ReadMessage((IMessage)(object)honamiStoryEquipItemInfo);
				HonamiStoryEquipItemInfo = honamiStoryEquipItemInfo;
				break;
			}
			}
		}
	}
}
