using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SummonRequest)]
public sealed class SummonRequest : IMessage<SummonRequest>, IMessage, IEquatable<SummonRequest>, IDeepCloneable<SummonRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int SummonerEntityIdFieldNumber = 7;

	private long summonerEntityId_;

	public const int SummonInfoFieldNumber = 11;

	private SummonRequestInfo summonInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SummonerEntityId
	{
		get
		{
			return summonerEntityId_;
		}
		set
		{
			summonerEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SummonRequestInfo SummonInfo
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

	public static SummonRequest Create()
	{
		return new SummonRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SummonRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SummonRequest(SummonRequest other)
		: this()
	{
		summonerEntityId_ = other.summonerEntityId_;
		summonInfo_ = ((other.summonInfo_ != null) ? other.summonInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SummonRequest Clone()
	{
		return new SummonRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SummonRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SummonRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SummonerEntityId != other.SummonerEntityId)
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
		if (SummonerEntityId != 0L)
		{
			num ^= SummonerEntityId.GetHashCode();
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
		if (SummonerEntityId != 0L)
		{
			output.WriteRawTag((byte)56);
			output.WriteInt64(SummonerEntityId);
		}
		if (summonInfo_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)SummonInfo);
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
		if (SummonerEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SummonerEntityId);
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
	public void MergeFrom(SummonRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.SummonerEntityId != 0L)
		{
			SummonerEntityId = other.SummonerEntityId;
		}
		if (other.summonInfo_ != null)
		{
			if (summonInfo_ == null)
			{
				SummonInfo = new SummonRequestInfo();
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
			case 56u:
				SummonerEntityId = input.ReadInt64();
				break;
			case 90u:
				if (summonInfo_ == null)
				{
					SummonInfo = new SummonRequestInfo();
				}
				input.ReadMessage((IMessage)(object)SummonInfo);
				break;
			}
		}
	}
}
