<template>
  <div class="home">
    <div class="header">
      <h1>Employees</h1>
      <router-link to="/add" class="btn primary">Add Employee</router-link>
    </div>

    <EmployeeList />
  </div>
</template>

<script>
import EmployeeList from '../components/EmployeeList.vue';

export default {
  components: { EmployeeList }
};
</script>

<style scoped>
.header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 1rem;
}
</style>
