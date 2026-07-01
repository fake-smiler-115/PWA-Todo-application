export const getTodos = async () => {
  const x = await fetch("http://localhost:5256/api/todo");
  return await x.json();
};

export const toggleTodo = async (todoId) => {
  const x = await fetch(
    `http://localhost:5256/api/todo/toggle/todoId=${todoId}`,
  );
  console.log(await x.json());
};
