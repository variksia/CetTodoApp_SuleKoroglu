using SQLite;

namespace CetTodoApp.Data;

public class TodoRepository
{
    SQLiteAsyncConnection _database;

    async Task Init()
    {
        if (_database is not null)
            return;

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "MyTodo.db3");

        _database = new SQLiteAsyncConnection(dbPath);

        await _database.CreateTableAsync<TodoItem>();
    }

    public async Task<List<TodoItem>> GetTodosAsync()
    {
        await Init();
        return await _database.Table<TodoItem>().ToListAsync();
    }

    public async Task<int> SaveTodoAsync(TodoItem item)
    {
        await Init();
        if (item.Id != 0)
            return await _database.UpdateAsync(item);
        else
            return await _database.InsertAsync(item);
    }

    public async Task<int> DeleteTodoAsync(TodoItem item)
    {
        await Init();
        return await _database.DeleteAsync(item);
    }
}