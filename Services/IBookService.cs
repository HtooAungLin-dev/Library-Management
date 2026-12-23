using System.Linq.Expressions;
using LibraryManagement.Data;
using LibraryManagement.Dtos;
using LibraryManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Services;

public interface IBookService : ICrudService<BookRequest, BookResponse>;
