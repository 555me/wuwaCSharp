using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.KurotatoUpgradeRewardNotify)]
public sealed class KurotatoUpgradeRewardNotify : IMessage<KurotatoUpgradeRewardNotify>, IMessage, IEquatable<KurotatoUpgradeRewardNotify>, IDeepCloneable<KurotatoUpgradeRewardNotify>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int PanelPbDataFieldNumber = 15;

	private KurotatoItemRewardPanelPbData panelPbData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoItemRewardPanelPbData PanelPbData
	{
		get
		{
			return panelPbData_;
		}
		set
		{
			panelPbData_ = value;
		}
	}

	public static KurotatoUpgradeRewardNotify Create()
	{
		return new KurotatoUpgradeRewardNotify();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoUpgradeRewardNotify()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoUpgradeRewardNotify(KurotatoUpgradeRewardNotify other)
		: this()
	{
		panelPbData_ = ((other.panelPbData_ != null) ? other.panelPbData_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KurotatoUpgradeRewardNotify Clone()
	{
		return new KurotatoUpgradeRewardNotify(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as KurotatoUpgradeRewardNotify);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KurotatoUpgradeRewardNotify other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(PanelPbData, other.PanelPbData))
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
		if (panelPbData_ != null)
		{
			num ^= PanelPbData.GetHashCode();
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
		if (panelPbData_ != null)
		{
			output.WriteRawTag((byte)122);
			output.WriteMessage((IMessage)(object)PanelPbData);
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
		if (panelPbData_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)PanelPbData);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KurotatoUpgradeRewardNotify other)
	{
		if (other == null)
		{
			return;
		}
		if (other.panelPbData_ != null)
		{
			if (panelPbData_ == null)
			{
				PanelPbData = new KurotatoItemRewardPanelPbData();
			}
			PanelPbData.MergeFrom(other.PanelPbData);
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
			if (num != 122)
			{
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				continue;
			}
			if (panelPbData_ == null)
			{
				PanelPbData = new KurotatoItemRewardPanelPbData();
			}
			input.ReadMessage((IMessage)(object)PanelPbData);
		}
	}
}
