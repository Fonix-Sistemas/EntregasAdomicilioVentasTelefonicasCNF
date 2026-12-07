<script setup>
import { ref } from 'vue';

import AppMenuItem from './AppMenuItem.vue';
import useMenuRoles from '@/composables/menuRoles';
const {menu} =useMenuRoles();

const model = ref(menu);
</script>

<template>
    <ul class="layout-menu">
        <template v-for="(item, i) in model" :key="item">
            <app-menu-item v-if="!item.separator" :item="item" :index="i"></app-menu-item>
            <li v-if="item.separator" class="menu-separator"></li>
        </template>
    </ul>
</template>

<style lang="scss" scoped></style>
