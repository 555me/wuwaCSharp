using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;

namespace Aki.Protocol;

[NetMessage(EMessageId.MaterialRequest)]
public sealed class MaterialRequest : IMessage<MaterialRequest>, IMessage, IEquatable<MaterialRequest>, IDeepCloneable<MaterialRequest>, IBufferMessage
{
	private UnknownFieldSet _unknownFields;

	public const int MaterialInfoFieldNumber = 5;

	private MaterialInfo materialInfo_;

	public const int CombatCommonFieldNumber = 6;

	private CombatCommon combatCommon_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor Descriptor => null;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MaterialInfo MaterialInfo
	{
		get
		{
			return materialInfo_;
		}
		set
		{
			materialInfo_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CombatCommon CombatCommon
	{
		get
		{
			return combatCommon_;
		}
		set
		{
			combatCommon_ = value;
		}
	}

	public static MaterialRequest Create()
	{
		return new MaterialRequest();
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MaterialRequest()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MaterialRequest(MaterialRequest other)
		: this()
	{
		materialInfo_ = ((other.materialInfo_ != null) ? other.materialInfo_.Clone() : null);
		combatCommon_ = ((other.combatCommon_ != null) ? other.combatCommon_.Clone() : null);
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MaterialRequest Clone()
	{
		return new MaterialRequest(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object other)
	{
		return Equals(other as MaterialRequest);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MaterialRequest other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (!object.Equals(MaterialInfo, other.MaterialInfo))
		{
			return false;
		}
		if (!object.Equals(CombatCommon, other.CombatCommon))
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
		if (materialInfo_ != null)
		{
			num ^= MaterialInfo.GetHashCode();
		}
		if (combatCommon_ != null)
		{
			num ^= CombatCommon.GetHashCode();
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
		if (materialInfo_ != null)
		{
			output.WriteRawTag((byte)42);
			output.WriteMessage((IMessage)(object)MaterialInfo);
		}
		if (combatCommon_ != null)
		{
			output.WriteRawTag((byte)50);
			output.WriteMessage((IMessage)(object)CombatCommon);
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
		if (materialInfo_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)MaterialInfo);
		}
		if (combatCommon_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize((IMessage)(object)CombatCommon);
		}
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MaterialRequest other)
	{
		if (other == null)
		{
			return;
		}
		if (other.materialInfo_ != null)
		{
			if (materialInfo_ == null)
			{
				MaterialInfo = new MaterialInfo();
			}
			MaterialInfo.MergeFrom(other.MaterialInfo);
		}
		if (other.combatCommon_ != null)
		{
			if (combatCommon_ == null)
			{
				CombatCommon = new CombatCommon();
			}
			CombatCommon.MergeFrom(other.CombatCommon);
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
			case 42u:
				if (materialInfo_ == null)
				{
					MaterialInfo = new MaterialInfo();
				}
				input.ReadMessage((IMessage)(object)MaterialInfo);
				break;
			case 50u:
				if (combatCommon_ == null)
				{
					CombatCommon = new CombatCommon();
				}
				input.ReadMessage((IMessage)(object)CombatCommon);
				break;
			}
		}
	}
}
