using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class RoguelikeActivityData : IMessage<RoguelikeActivityData>, IMessage, IEquatable<RoguelikeActivityData>, IDeepCloneable<RoguelikeActivityData>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int BeginOpenTimeFieldNumber = 1;

	private long beginOpenTime_;

	public const int EndOpenTimeFieldNumber = 2;

	private long endOpenTime_;

	public const int RogueSeasonDataFieldNumber = 3;

	private RogueSeasonData rogueSeasonData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long BeginOpenTime
	{
		get
		{
			return beginOpenTime_;
		}
		set
		{
			beginOpenTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long EndOpenTime
	{
		get
		{
			return endOpenTime_;
		}
		set
		{
			endOpenTime_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RogueSeasonData RogueSeasonData
	{
		get
		{
			return rogueSeasonData_;
		}
		set
		{
			rogueSeasonData_ = value;
		}
	}

	public static RoguelikeActivityData Create()
	{
		return new RoguelikeActivityData();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeActivityData()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeActivityData(RoguelikeActivityData other)
		: this()
	{
		beginOpenTime_ = other.beginOpenTime_;
		endOpenTime_ = other.endOpenTime_;
		rogueSeasonData_ = ((other.rogueSeasonData_ != null) ? other.rogueSeasonData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoguelikeActivityData Clone()
	{
		return new RoguelikeActivityData(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoguelikeActivityData);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoguelikeActivityData other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (BeginOpenTime != other.BeginOpenTime)
		{
			return false;
		}
		if (EndOpenTime != other.EndOpenTime)
		{
			return false;
		}
		if (!object.Equals(RogueSeasonData, other.RogueSeasonData))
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
		if (BeginOpenTime != 0L)
		{
			num ^= BeginOpenTime.GetHashCode();
		}
		if (EndOpenTime != 0L)
		{
			num ^= EndOpenTime.GetHashCode();
		}
		if (rogueSeasonData_ != null)
		{
			num ^= RogueSeasonData.GetHashCode();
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
		if (BeginOpenTime != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(BeginOpenTime);
		}
		if (EndOpenTime != 0L)
		{
			output.WriteRawTag((byte)16);
			output.WriteInt64(EndOpenTime);
		}
		if (rogueSeasonData_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)RogueSeasonData);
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
		if (BeginOpenTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(BeginOpenTime);
		}
		if (EndOpenTime != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EndOpenTime);
		}
		if (rogueSeasonData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)RogueSeasonData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoguelikeActivityData other)
	{
		if (other == null)
		{
			return;
		}
		if (other.BeginOpenTime != 0L)
		{
			BeginOpenTime = other.BeginOpenTime;
		}
		if (other.EndOpenTime != 0L)
		{
			EndOpenTime = other.EndOpenTime;
		}
		if (other.rogueSeasonData_ != null)
		{
			if (rogueSeasonData_ == null)
			{
				RogueSeasonData = new RogueSeasonData();
			}
			RogueSeasonData.MergeFrom(other.RogueSeasonData);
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
				BeginOpenTime = input.ReadInt64();
				break;
			case 16u:
				EndOpenTime = input.ReadInt64();
				break;
			case 26u:
				if (rogueSeasonData_ == null)
				{
					RogueSeasonData = new RogueSeasonData();
				}
				input.ReadMessage((IMessage)(object)RogueSeasonData);
				break;
			}
		}
	}
}
