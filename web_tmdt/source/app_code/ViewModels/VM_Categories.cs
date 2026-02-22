using System;

public class VM_Category : VM_Base
{
	public string RetailerId { get; set; }
	public int? ParentId { get; set; }
	public DateTime CreatedDate { get; set; } 

	public PP_Category MapToEntity(VM_Category cat)
	{
		return new PP_Category
		{
			CategoryId = cat.CategoryId,
			Title = cat.CategoryName,
			RetailerId = cat.RetailerId,
			ParentId = cat.ParentId ?? 0,
			CreatedTime = cat.CreatedDate
		};
	}
}