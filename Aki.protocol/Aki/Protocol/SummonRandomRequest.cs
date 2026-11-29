using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SummonRandomRequest)]
public sealed class SummonRandomRequest : IMessage<SummonRandomRequest>, IMessage, IEquatable<SummonRandomRequest>, IDeepCloneable<SummonRandomRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SummonerIdFieldNumber = 14;

	private long summonerId_;

	public const int SummonInfoFieldNumber = 9;

	private RandomSummonRequestInfo summonInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SummonerId
	{
		get
		{
			return summonerId_;
		}
		set
		{
			summonerId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RandomSummonRequestInfo SummonInfo
	{
		get
		{
			return summonInfo_;
		}
		set
		{
			summonInfo_ = value;
		}
	}

	public static SummonRandomRequest Create()
	{
		return new SummonRandomRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SummonRandomRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SummonRandomRequest(SummonRandomRequest other)
		: this()
	{
		summonerId_ = other.summonerId_;
		summonInfo_ = ((other.summonInfo_ != null) ? other.summonInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SummonRandomRequest Clone()
	{
		return new SummonRandomRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SummonRandomRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SummonRandomRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SummonerId != other.SummonerId)
		{
			return false;
		}
		if (!object.Equals(SummonInfo, other.SummonInfo))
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
		if (SummonerId != 0L)
		{
			num ^= SummonerId.GetHashCode();
		}
		if (summonInfo_ != null)
		{
			num ^= SummonInfo.GetHashCode();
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
		if (summonInfo_ != null)
		{
			output.WriteRawTag((byte)74);
			output.WriteMessage((IMessage)(object)SummonInfo);
		}
		if (SummonerId != 0L)
		{
			output.WriteRawTag((byte)112);
			output.WriteInt64(SummonerId);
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
		if (SummonerId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SummonerId);
		}
		if (summonInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SummonInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SummonRandomRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.SummonerId != 0L)
		{
			SummonerId = other.SummonerId;
		}
		if (other.summonInfo_ != null)
		{
			if (summonInfo_ == null)
			{
				SummonInfo = new RandomSummonRequestInfo();
			}
			SummonInfo.MergeFrom(other.SummonInfo);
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
			case 74u:
				if (summonInfo_ == null)
				{
					SummonInfo = new RandomSummonRequestInfo();
				}
				input.ReadMessage((IMessage)(object)SummonInfo);
				break;
			case 112u:
				SummonerId = input.ReadInt64();
				break;
			}
		}
	}
}
