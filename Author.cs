using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using Microsoft.CodeAnalysis.FlowAnalysis.DataFlow;

namespace Matean_Razvan_Lab2.Models
{
	public class Author
	{
		public int ID {get; set;}
		public string Firstname { get; set; } = string.Empty;
		public string LastName {  get; set; } = string.Empty;
		public ICollection<Book>? Books { get; set; }
	}
}