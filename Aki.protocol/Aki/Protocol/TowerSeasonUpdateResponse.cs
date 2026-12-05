using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.TowerSeasonUpdateResponse)]
public sealed class TowerSeasonUpdateResponse : IMessage<TowerSeasonUpdateResponse>, IMessage, IEquatable<TowerSeasonUpdateResponse>, IDeepCloneable<TowerSeasonUpdateResponse>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TowerInfoFieldNumber = 4;

	private TowerInfo towerInfo_;

	public const int MaxUnlockDifficultyFieldNumber = 13;

	private int maxUnlockDifficulty_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerInfo TowerInfo
	{
		get
		{
			return towerInfo_;
		}
		set
		{
			towerInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int MaxUnlockDifficulty
	{
		get
		{
			return maxUnlockDifficulty_;
		}
		set
		{
			maxUnlockDifficulty_ = value;
		}
	}

	public static TowerSeasonUpdateResponse Create()
	{
		return new TowerSeasonUpdateResponse();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerSeasonUpdateResponse()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerSeasonUpdateResponse(TowerSeasonUpdateResponse other)
		: this()
	{
		towerInfo_ = ((other.towerInfo_ != null) ? other.towerInfo_.Clone() : null);
		maxUnlockDifficulty_ = other.maxUnlockDifficulty_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public TowerSeasonUpdateResponse Clone()
	{
		return new TowerSeasonUpdateResponse(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as TowerSeasonUpdateResponse);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(TowerSeasonUpdateResponse other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(TowerInfo, other.TowerInfo))
		{
			return false;
		}
		if (MaxUnlockDifficulty != other.MaxUnlockDifficulty)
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
		if (towerInfo_ != null)
		{
			num ^= TowerInfo.GetHashCode();
		}
		if (MaxUnlockDifficulty != 0)
		{
			num ^= MaxUnlockDifficulty.GetHashCode();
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
		if (towerInfo_ != null)
		{
			output.WriteRawTag((byte)34);
			output.WriteMessage((IMessage)(object)TowerInfo);
		}
		if (MaxUnlockDifficulty != 0)
		{
			output.WriteRawTag((byte)104);
			output.WriteInt32(MaxUnlockDifficulty);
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
		if (towerInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TowerInfo);
		}
		if (MaxUnlockDifficulty != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(MaxUnlockDifficulty);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(TowerSeasonUpdateResponse other)
	{
		if (other == null)
		{
			return;
		}
		if (other.towerInfo_ != null)
		{
			if (towerInfo_ == null)
			{
				TowerInfo = new TowerInfo();
			}
			TowerInfo.MergeFrom(other.TowerInfo);
		}
		if (other.MaxUnlockDifficulty != 0)
		{
			MaxUnlockDifficulty = other.MaxUnlockDifficulty;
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
			case 34u:
				if (towerInfo_ == null)
				{
					TowerInfo = new TowerInfo();
				}
				input.ReadMessage((IMessage)(object)TowerInfo);
				break;
			case 104u:
				MaxUnlockDifficulty = input.ReadInt32();
				break;
			}
		}
	}
}
