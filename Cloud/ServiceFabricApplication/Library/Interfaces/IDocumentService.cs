using Microsoft.ServiceFabric.Services.Remoting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Interfaces
{
    public interface IDocumentService : IService
    {
        Task AddFileAsync(string name, string path);
        Task<List<FileItem>> GetFilesAsync();
    }
}
