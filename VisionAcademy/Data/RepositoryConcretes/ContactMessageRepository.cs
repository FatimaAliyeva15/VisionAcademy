using Core.Models;
using Core.RepositoryAbstract;
using System;
using System.Collections.Generic;
using System.Text;

namespace Data.RepositoryConcretes
{
    public class ContactMessageRepository: GenericReppository<ContactMessage>, IContactMessageRepository
    {
    }
}
