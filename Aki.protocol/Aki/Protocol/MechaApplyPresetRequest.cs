using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MechaApplyPresetRequest)]
public sealed class MechaApplyPresetRequest : IMessage<MechaApplyPresetRequest>, IMessage, IEquatable<MechaApplyPresetRequest>, IDeepCloneable<MechaApplyPresetRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int OfficialPresetIdFieldNumber = 8;

	private int officialPresetId_;

	public const int PlayerPresetIdFieldNumber = 12;

	private int playerPresetId_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int OfficialPresetId
	{
		get
		{
			return officialPresetId_;
		}
		set
		{
			officialPresetId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int PlayerPresetId
	{
		get
		{
			return playerPresetId_;
		}
		set
		{
			playerPresetId_ = value;
		}
	}

	public static MechaApplyPresetRequest Create()
	{
		return new MechaApplyPresetRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaApplyPresetRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaApplyPresetRequest(MechaApplyPresetRequest other)
		: this()
	{
		officialPresetId_ = other.officialPresetId_;
		playerPresetId_ = other.playerPresetId_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MechaApplyPresetRequest Clone()
	{
		return new MechaApplyPresetRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MechaApplyPresetRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MechaApplyPresetRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (OfficialPresetId != other.OfficialPresetId)
		{
			return false;
		}
		if (PlayerPresetId != other.PlayerPresetId)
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
		if (OfficialPresetId != 0)
		{
			num ^= OfficialPresetId.GetHashCode();
		}
		if (PlayerPresetId != 0)
		{
			num ^= PlayerPresetId.GetHashCode();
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
		if (OfficialPresetId != 0)
		{
			output.WriteRawTag((byte)64);
			output.WriteInt32(OfficialPresetId);
		}
		if (PlayerPresetId != 0)
		{
			output.WriteRawTag((byte)96);
			output.WriteInt32(PlayerPresetId);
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
		if (OfficialPresetId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(OfficialPresetId);
		}
		if (PlayerPresetId != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(PlayerPresetId);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MechaApplyPresetRequest other)
	{
		if (other != null)
		{
			if (other.OfficialPresetId != 0)
			{
				OfficialPresetId = other.OfficialPresetId;
			}
			if (other.PlayerPresetId != 0)
			{
				PlayerPresetId = other.PlayerPresetId;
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
			case 64u:
				OfficialPresetId = input.ReadInt32();
				break;
			case 96u:
				PlayerPresetId = input.ReadInt32();
				break;
			}
		}
	}
}
