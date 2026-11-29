using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public sealed class ConnectEntityInfo : IMessage<ConnectEntityInfo>, IMessage, IEquatable<ConnectEntityInfo>, IDeepCloneable<ConnectEntityInfo>, IBufferMessage
{
	private static readonly MessageParser<ConnectEntityInfo> _parser = new MessageParser<ConnectEntityInfo>((Func<ConnectEntityInfo>)(() => new ConnectEntityInfo()));

	private UnknownFieldSet _unknownFields;

	public const int SrcEntityIdFieldNumber = 1;

	private long srcEntityId_;

	public const int TargetEntityInfosFieldNumber = 2;

	private static readonly FieldCodec<ConnectEntityTarget> _repeated_targetEntityInfos_codec = FieldCodec.ForMessage<ConnectEntityTarget>(18u, ConnectEntityTarget.Parser);

	private readonly RepeatedField<ConnectEntityTarget> targetEntityInfos_ = new RepeatedField<ConnectEntityTarget>();

	public const int IsConnectFieldNumber = 3;

	private bool isConnect_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ConnectEntityInfo> Parser => _parser;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long SrcEntityId
	{
		get
		{
			return srcEntityId_;
		}
		set
		{
			srcEntityId_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ConnectEntityTarget> TargetEntityInfos => targetEntityInfos_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool IsConnect
	{
		get
		{
			return isConnect_;
		}
		set
		{
			isConnect_ = value;
		}
	}

	public static ConnectEntityInfo Create()
	{
		return new ConnectEntityInfo();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConnectEntityInfo()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConnectEntityInfo(ConnectEntityInfo other)
		: this()
	{
		srcEntityId_ = other.srcEntityId_;
		targetEntityInfos_ = other.targetEntityInfos_.Clone();
		isConnect_ = other.isConnect_;
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ConnectEntityInfo Clone()
	{
		return new ConnectEntityInfo(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as ConnectEntityInfo);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ConnectEntityInfo other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (SrcEntityId != other.SrcEntityId)
		{
			return false;
		}
		if (!targetEntityInfos_.Equals(other.targetEntityInfos_))
		{
			return false;
		}
		if (IsConnect != other.IsConnect)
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
		if (SrcEntityId != 0L)
		{
			num ^= SrcEntityId.GetHashCode();
		}
		num ^= ((object)targetEntityInfos_).GetHashCode();
		if (IsConnect)
		{
			num ^= IsConnect.GetHashCode();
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
		if (SrcEntityId != 0L)
		{
			output.WriteRawTag((byte)8);
			output.WriteInt64(SrcEntityId);
		}
		targetEntityInfos_.WriteTo(ref output, _repeated_targetEntityInfos_codec);
		if (IsConnect)
		{
			output.WriteRawTag((byte)24);
			output.WriteBool(IsConnect);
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
		if (SrcEntityId != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(SrcEntityId);
		}
		num += targetEntityInfos_.CalculateSize(_repeated_targetEntityInfos_codec);
		if (IsConnect)
		{
			num += 2;
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ConnectEntityInfo other)
	{
		if (other != null)
		{
			if (other.SrcEntityId != 0L)
			{
				SrcEntityId = other.SrcEntityId;
			}
			targetEntityInfos_.Add((IEnumerable<ConnectEntityTarget>)other.targetEntityInfos_);
			if (other.IsConnect)
			{
				IsConnect = other.IsConnect;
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
			case 8u:
				SrcEntityId = input.ReadInt64();
				break;
			case 18u:
				targetEntityInfos_.AddEntriesFrom(ref input, _repeated_targetEntityInfos_codec);
				break;
			case 24u:
				IsConnect = input.ReadBool();
				break;
			}
		}
	}
}
