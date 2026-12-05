using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.RoleTowerTokenUpdateNotify)]
public sealed class RoleTowerTokenUpdateNotify : IMessage<RoleTowerTokenUpdateNotify>, IMessage, IEquatable<RoleTowerTokenUpdateNotify>, IDeepCloneable<RoleTowerTokenUpdateNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int TokenPanelInfoFieldNumber = 3;

	private RoleTowerTokenPanelInfo tokenPanelInfo_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerTokenPanelInfo TokenPanelInfo
	{
		get
		{
			return tokenPanelInfo_;
		}
		set
		{
			tokenPanelInfo_ = value;
		}
	}

	public static RoleTowerTokenUpdateNotify Create()
	{
		return new RoleTowerTokenUpdateNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerTokenUpdateNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerTokenUpdateNotify(RoleTowerTokenUpdateNotify other)
		: this()
	{
		tokenPanelInfo_ = ((other.tokenPanelInfo_ != null) ? other.tokenPanelInfo_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RoleTowerTokenUpdateNotify Clone()
	{
		return new RoleTowerTokenUpdateNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as RoleTowerTokenUpdateNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(RoleTowerTokenUpdateNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(TokenPanelInfo, other.TokenPanelInfo))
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
		if (tokenPanelInfo_ != null)
		{
			num ^= TokenPanelInfo.GetHashCode();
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
		if (tokenPanelInfo_ != null)
		{
			output.WriteRawTag((byte)26);
			output.WriteMessage((IMessage)(object)TokenPanelInfo);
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
		if (tokenPanelInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)TokenPanelInfo);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(RoleTowerTokenUpdateNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.tokenPanelInfo_ != null)
		{
			if (tokenPanelInfo_ == null)
			{
				TokenPanelInfo = new RoleTowerTokenPanelInfo();
			}
			TokenPanelInfo.MergeFrom(other.TokenPanelInfo);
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
			if (num != 26)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (tokenPanelInfo_ == null)
			{
				TokenPanelInfo = new RoleTowerTokenPanelInfo();
			}
			input.ReadMessage((IMessage)(object)TokenPanelInfo);
		}
	}
}
