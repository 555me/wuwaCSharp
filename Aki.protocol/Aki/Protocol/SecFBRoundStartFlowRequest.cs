using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.SecFBRoundStartFlowRequest)]
public sealed class SecFBRoundStartFlowRequest : IMessage<SecFBRoundStartFlowRequest>, IMessage, IEquatable<SecFBRoundStartFlowRequest>, IDeepCloneable<SecFBRoundStartFlowRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int LogIdFieldNumber = 6;

	private long logId_;

	public const int ClientStartTimeFieldNumber = 12;

	private string clientStartTime_ = "";

	public const int SrvFighter1InfoFieldNumber = 10;

	private SrvFighterInfo srvFighter1Info_;

	public const int SrvFighter2InfoFieldNumber = 14;

	private SrvFighterInfo srvFighter2Info_;

	public const int SrvFighter3InfoFieldNumber = 2;

	private SrvFighterInfo srvFighter3Info_;

	public const int SrvFighter4InfoFieldNumber = 11;

	private SrvFighterInfo srvFighter4Info_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long LogId
	{
		get
		{
			return logId_;
		}
		set
		{
			logId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string ClientStartTime
	{
		get
		{
			return clientStartTime_;
		}
		set
		{
			clientStartTime_ = ProtoPreconditions.CheckNotNull<string>(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SrvFighterInfo SrvFighter1Info
	{
		get
		{
			return srvFighter1Info_;
		}
		set
		{
			srvFighter1Info_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SrvFighterInfo SrvFighter2Info
	{
		get
		{
			return srvFighter2Info_;
		}
		set
		{
			srvFighter2Info_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SrvFighterInfo SrvFighter3Info
	{
		get
		{
			return srvFighter3Info_;
		}
		set
		{
			srvFighter3Info_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SrvFighterInfo SrvFighter4Info
	{
		get
		{
			return srvFighter4Info_;
		}
		set
		{
			srvFighter4Info_ = value;
		}
	}

	public static SecFBRoundStartFlowRequest Create()
	{
		return new SecFBRoundStartFlowRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SecFBRoundStartFlowRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SecFBRoundStartFlowRequest(SecFBRoundStartFlowRequest other)
		: this()
	{
		logId_ = other.logId_;
		clientStartTime_ = other.clientStartTime_;
		srvFighter1Info_ = ((other.srvFighter1Info_ != null) ? other.srvFighter1Info_.Clone() : null);
		srvFighter2Info_ = ((other.srvFighter2Info_ != null) ? other.srvFighter2Info_.Clone() : null);
		srvFighter3Info_ = ((other.srvFighter3Info_ != null) ? other.srvFighter3Info_.Clone() : null);
		srvFighter4Info_ = ((other.srvFighter4Info_ != null) ? other.srvFighter4Info_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public SecFBRoundStartFlowRequest Clone()
	{
		return new SecFBRoundStartFlowRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as SecFBRoundStartFlowRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(SecFBRoundStartFlowRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (LogId != other.LogId)
		{
			return false;
		}
		if (ClientStartTime != other.ClientStartTime)
		{
			return false;
		}
		if (!object.Equals(SrvFighter1Info, other.SrvFighter1Info))
		{
			return false;
		}
		if (!object.Equals(SrvFighter2Info, other.SrvFighter2Info))
		{
			return false;
		}
		if (!object.Equals(SrvFighter3Info, other.SrvFighter3Info))
		{
			return false;
		}
		if (!object.Equals(SrvFighter4Info, other.SrvFighter4Info))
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
		if (LogId != 0L)
		{
			num ^= LogId.GetHashCode();
		}
		if (ClientStartTime.Length != 0)
		{
			num ^= ClientStartTime.GetHashCode();
		}
		if (srvFighter1Info_ != null)
		{
			num ^= SrvFighter1Info.GetHashCode();
		}
		if (srvFighter2Info_ != null)
		{
			num ^= SrvFighter2Info.GetHashCode();
		}
		if (srvFighter3Info_ != null)
		{
			num ^= SrvFighter3Info.GetHashCode();
		}
		if (srvFighter4Info_ != null)
		{
			num ^= SrvFighter4Info.GetHashCode();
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
		if (srvFighter3Info_ != null)
		{
			output.WriteRawTag((byte)18);
			output.WriteMessage((IMessage)(object)SrvFighter3Info);
		}
		if (LogId != 0L)
		{
			output.WriteRawTag((byte)48);
			output.WriteInt64(LogId);
		}
		if (srvFighter1Info_ != null)
		{
			output.WriteRawTag((byte)82);
			output.WriteMessage((IMessage)(object)SrvFighter1Info);
		}
		if (srvFighter4Info_ != null)
		{
			output.WriteRawTag((byte)90);
			output.WriteMessage((IMessage)(object)SrvFighter4Info);
		}
		if (ClientStartTime.Length != 0)
		{
			output.WriteRawTag((byte)98);
			output.WriteString(ClientStartTime);
		}
		if (srvFighter2Info_ != null)
		{
			output.WriteRawTag((byte)114);
			output.WriteMessage((IMessage)(object)SrvFighter2Info);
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
		if (LogId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(LogId);
		}
		if (ClientStartTime.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ClientStartTime);
		}
		if (srvFighter1Info_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SrvFighter1Info);
		}
		if (srvFighter2Info_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SrvFighter2Info);
		}
		if (srvFighter3Info_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SrvFighter3Info);
		}
		if (srvFighter4Info_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)SrvFighter4Info);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(SecFBRoundStartFlowRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.LogId != 0L)
		{
			LogId = other.LogId;
		}
		if (other.ClientStartTime.Length != 0)
		{
			ClientStartTime = other.ClientStartTime;
		}
		if (other.srvFighter1Info_ != null)
		{
			if (srvFighter1Info_ == null)
			{
				SrvFighter1Info = new SrvFighterInfo();
			}
			SrvFighter1Info.MergeFrom(other.SrvFighter1Info);
		}
		if (other.srvFighter2Info_ != null)
		{
			if (srvFighter2Info_ == null)
			{
				SrvFighter2Info = new SrvFighterInfo();
			}
			SrvFighter2Info.MergeFrom(other.SrvFighter2Info);
		}
		if (other.srvFighter3Info_ != null)
		{
			if (srvFighter3Info_ == null)
			{
				SrvFighter3Info = new SrvFighterInfo();
			}
			SrvFighter3Info.MergeFrom(other.SrvFighter3Info);
		}
		if (other.srvFighter4Info_ != null)
		{
			if (srvFighter4Info_ == null)
			{
				SrvFighter4Info = new SrvFighterInfo();
			}
			SrvFighter4Info.MergeFrom(other.SrvFighter4Info);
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
			case 18u:
				if (srvFighter3Info_ == null)
				{
					SrvFighter3Info = new SrvFighterInfo();
				}
				input.ReadMessage((IMessage)(object)SrvFighter3Info);
				break;
			case 48u:
				LogId = input.ReadInt64();
				break;
			case 82u:
				if (srvFighter1Info_ == null)
				{
					SrvFighter1Info = new SrvFighterInfo();
				}
				input.ReadMessage((IMessage)(object)SrvFighter1Info);
				break;
			case 90u:
				if (srvFighter4Info_ == null)
				{
					SrvFighter4Info = new SrvFighterInfo();
				}
				input.ReadMessage((IMessage)(object)SrvFighter4Info);
				break;
			case 98u:
				ClientStartTime = input.ReadString();
				break;
			case 114u:
				if (srvFighter2Info_ == null)
				{
					SrvFighter2Info = new SrvFighterInfo();
				}
				input.ReadMessage((IMessage)(object)SrvFighter2Info);
				break;
			}
		}
	}
}
